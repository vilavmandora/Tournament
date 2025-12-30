using MongoDB.Driver;
using Scorer.Model;
using Microsoft.Extensions.Configuration;

namespace Scorer.Services.MongoDB
{
    public class MongoVideoService : IMongoVideoService
    {
        private readonly IMongoCollection<VideoAnalysis> _videoCollection;
        private readonly ILogger<MongoVideoService> _logger;

        public MongoVideoService(IConfiguration configuration, ILogger<MongoVideoService> logger)
        {
            _logger = logger;
            var connectionString = configuration["MongoDB:ConnectionString"] ?? "mongodb://localhost:27017";
            var databaseName = configuration["MongoDB:DatabaseName"] ?? "GameScorer";
            var collectionName = configuration["MongoDB:VideoCollection"] ?? "VideoAnalyses";

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _videoCollection = database.GetCollection<VideoAnalysis>(collectionName);

            // Create indexes
            _videoCollection.Indexes.CreateOne(
                new CreateIndexModel<VideoAnalysis>(Builders<VideoAnalysis>.IndexKeys.Ascending(x => x.VideoId)));
            _videoCollection.Indexes.CreateOne(
                new CreateIndexModel<VideoAnalysis>(Builders<VideoAnalysis>.IndexKeys.Ascending(x => x.MatchId)));
        }

        public async Task<VideoAnalysis> CreateVideoAnalysisAsync(VideoAnalysis analysis)
        {
            try
            {
                await _videoCollection.InsertOneAsync(analysis);
                return analysis;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating video analysis: {ex.Message}");
                throw;
            }
        }

        public async Task<VideoAnalysis?> GetVideoAnalysisAsync(string videoId)
        {
            try
            {
                return await _videoCollection.Find(x => x.VideoId == videoId).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting video analysis: {ex.Message}");
                return null;
            }
        }

        public async Task<List<VideoAnalysis>> GetVideoAnalysesByMatchIdAsync(int matchId)
        {
            try
            {
                return await _videoCollection.Find(x => x.MatchId == matchId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting video analyses by match: {ex.Message}");
                return new List<VideoAnalysis>();
            }
        }

        public async Task UpdateVideoAnalysisAsync(VideoAnalysis analysis)
        {
            try
            {
                await _videoCollection.ReplaceOneAsync(x => x.Id == analysis.Id, analysis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating video analysis: {ex.Message}");
                throw;
            }
        }

        public async Task<List<DetectedEvent>> GetEventsByVideoIdAsync(string videoId)
        {
            try
            {
                var analysis = await GetVideoAnalysisAsync(videoId);
                return analysis?.DetectedEvents ?? new List<DetectedEvent>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting events by video ID: {ex.Message}");
                return new List<DetectedEvent>();
            }
        }
    }
}

