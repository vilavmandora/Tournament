using YoutubeExplode;
using YoutubeExplode.Videos;
using Scorer.Model;
using Scorer.Services.MongoDB;
using Scorer.Services.Kafka;
using Scorer.Services.Redis;
using Scorer.Services.ML;
using FFMpegCore;
using System.Drawing;
using System.Drawing.Imaging;

namespace Scorer.Services.Video
{
    public class VideoAnalysisService : IVideoAnalysisService
    {
        private readonly IMongoVideoService _mongoService;
        private readonly IKafkaProducerService _kafkaProducer;
        private readonly IRedisCacheService _redisCache;
        private readonly IGameEventMLService _mlService;
        private readonly ILogger<VideoAnalysisService> _logger;
        private readonly string _videoStoragePath;

        public VideoAnalysisService(
            IMongoVideoService mongoService,
            IKafkaProducerService kafkaProducer,
            IRedisCacheService redisCache,
            IGameEventMLService mlService,
            IConfiguration configuration,
            ILogger<VideoAnalysisService> logger)
        {
            _mongoService = mongoService;
            _kafkaProducer = kafkaProducer;
            _redisCache = redisCache;
            _mlService = mlService;
            _logger = logger;
            _videoStoragePath = configuration["VideoStorage:Path"] ?? Path.Combine(Directory.GetCurrentDirectory(), "Videos");

            Directory.CreateDirectory(_videoStoragePath);
        }

        public async Task<VideoAnalysis> StartVideoAnalysisAsync(string videoUrl, int matchId)
        {
            try
            {
                // Extract video ID from YouTube URL
                var videoId = ExtractVideoId(videoUrl);
                if (string.IsNullOrEmpty(videoId))
                {
                    throw new ArgumentException("Invalid YouTube URL");
                }

                // Check if analysis already exists
                var existing = await _mongoService.GetVideoAnalysisAsync(videoId);
                if (existing != null)
                {
                    return existing;
                }

                // Create new analysis record
                var analysis = new VideoAnalysis
                {
                    VideoUrl = videoUrl,
                    VideoId = videoId,
                    MatchId = matchId,
                    Status = "Pending"
                };

                analysis = await _mongoService.CreateVideoAnalysisAsync(analysis);

                // Create processing job and send to Kafka
                var job = new VideoProcessingJob
                {
                    VideoUrl = videoUrl,
                    MatchId = matchId,
                    Status = "Queued"
                };

                await _kafkaProducer.ProduceVideoProcessingJobAsync(job);

                // Cache status in Redis
                await _redisCache.SetAsync($"video:status:{videoId}", analysis, TimeSpan.FromHours(24));

                return analysis;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error starting video analysis: {ex.Message}");
                throw;
            }
        }

        public async Task ProcessVideoAsync(VideoProcessingJob job)
        {
            var videoId = ExtractVideoId(job.VideoUrl);
            if (string.IsNullOrEmpty(videoId))
            {
                _logger.LogError($"Invalid video URL: {job.VideoUrl}");
                return;
            }

            try
            {
                // Update status to Processing
                var analysis = await _mongoService.GetVideoAnalysisAsync(videoId);
                if (analysis == null)
                {
                    analysis = new VideoAnalysis
                    {
                        VideoUrl = job.VideoUrl,
                        VideoId = videoId,
                        MatchId = job.MatchId,
                        Status = "Processing"
                    };
                    analysis = await _mongoService.CreateVideoAnalysisAsync(analysis);
                }
                else
                {
                    analysis.Status = "Processing";
                    await _mongoService.UpdateVideoAnalysisAsync(analysis);
                }

                await _redisCache.SetAsync($"video:status:{videoId}", analysis);

                // Download video from YouTube
                _logger.LogInformation($"Downloading video: {videoId}");
                var youtube = new YoutubeClient();
                var video = await youtube.Videos.GetAsync(job.VideoUrl);
                var streamManifest = await youtube.Videos.Streams.GetManifestAsync(videoId);
                var streamInfo = streamManifest.GetMuxedStreams().OrderByDescending(s => s.VideoQuality).FirstOrDefault();

                var videoPath = Path.Combine(_videoStoragePath, $"{videoId}.mp4");
                await youtube.Videos.Streams.DownloadAsync(streamInfo, videoPath);

                // Extract frames and analyze
                _logger.LogInformation($"Processing video frames: {videoId}");
                var detectedEvents = await AnalyzeVideoFramesAsync(videoPath, videoId);

                // Update analysis with results
                analysis.DetectedEvents = detectedEvents;
                analysis.Status = "Completed";
                analysis.ProcessedAt = DateTime.UtcNow;
                await _mongoService.UpdateVideoAnalysisAsync(analysis);

                // Cache results in Redis
                await _redisCache.SetAsync($"video:events:{videoId}", detectedEvents, TimeSpan.FromHours(24));

                // Publish events to Kafka for real-time updates
                foreach (var evt in detectedEvents)
                {
                    await _kafkaProducer.ProduceGameEventAsync(evt);
                }

                _logger.LogInformation($"Video analysis completed: {videoId}, {detectedEvents.Count} events detected");

                // Cleanup video file
                if (File.Exists(videoPath))
                {
                    File.Delete(videoPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing video: {ex.Message}");
                
                // Update status to Failed
                var analysis = await _mongoService.GetVideoAnalysisAsync(videoId);
                if (analysis != null)
                {
                    analysis.Status = "Failed";
                    await _mongoService.UpdateVideoAnalysisAsync(analysis);
                }
            }
        }

        private async Task<List<DetectedEvent>> AnalyzeVideoFramesAsync(string videoPath, string videoId)
        {
            var events = new List<DetectedEvent>();
            var frameInterval = 1.0; // Analyze every 1 second

            try
            {
                // Get video duration
                var videoInfo = await FFProbe.AnalyseAsync(videoPath);
                var duration = videoInfo.Duration.TotalSeconds;

                // Extract frames at intervals
                for (double timestamp = 0; timestamp < duration; timestamp += frameInterval)
                {
                    var framePath = Path.Combine(_videoStoragePath, $"{videoId}_frame_{timestamp:F1}.jpg");
                    
                    // Extract frame using FFMpeg
                    await FFMpeg.SnapshotAsync(videoPath, framePath, captureTime: TimeSpan.FromSeconds(timestamp));

                    // Read frame and analyze
                    var frameData = await File.ReadAllBytesAsync(framePath);
                    var detectedEvent = await _mlService.DetectEventAsync(frameData, timestamp);

                    if (detectedEvent != null)
                    {
                        detectedEvent.VideoAnalysisId = 0; // Will be set when saving
                        events.Add(detectedEvent);
                    }

                    // Cleanup frame file
                    if (File.Exists(framePath))
                    {
                        File.Delete(framePath);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error analyzing video frames: {ex.Message}");
            }

            return events;
        }

        public async Task<VideoAnalysis?> GetAnalysisStatusAsync(string videoId)
        {
            // Try Redis cache first
            var cached = await _redisCache.GetAsync<VideoAnalysis>($"video:status:{videoId}");
            if (cached != null)
            {
                return cached;
            }

            // Fallback to MongoDB
            return await _mongoService.GetVideoAnalysisAsync(videoId);
        }

        private string ExtractVideoId(string url)
        {
            try
            {
                var uri = new Uri(url);
                if (uri.Host.Contains("youtube.com"))
                {
                    // Parse query string manually
                    var query = uri.Query.TrimStart('?');
                    var queryParams = query.Split('&')
                        .Select(p => p.Split('='))
                        .Where(p => p.Length == 2)
                        .ToDictionary(p => Uri.UnescapeDataString(p[0]), p => Uri.UnescapeDataString(p[1]));
                    
                    if (queryParams.ContainsKey("v"))
                        return queryParams["v"];
                }
                else if (uri.Host.Contains("youtu.be"))
                {
                    return uri.AbsolutePath.TrimStart('/');
                }
            }
            catch
            {
                // If URL parsing fails, assume it's already a video ID
                return url;
            }

            return string.Empty;
        }
    }
}

