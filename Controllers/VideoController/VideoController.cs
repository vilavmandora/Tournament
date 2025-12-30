using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scorer.Dtos;
using Scorer.Services.Video;
using Scorer.Services.MongoDB;
using Scorer.Services.ML;

namespace Scorer.Controllers.VideoController
{
    [ApiController]
    [Route("api/video")]
    public class VideoController : ControllerBase
    {
        private readonly IVideoAnalysisService _videoAnalysisService;
        private readonly IMongoVideoService _mongoService;
        private readonly IGameEventMLService _mlService;
        private readonly ILogger<VideoController> _logger;

        public VideoController(
            IVideoAnalysisService videoAnalysisService,
            IMongoVideoService mongoService,
            IGameEventMLService mlService,
            ILogger<VideoController> logger)
        {
            _videoAnalysisService = videoAnalysisService;
            _mongoService = mongoService;
            _mlService = mlService;
            _logger = logger;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("upload")]
        public async Task<IActionResult> UploadVideo([FromBody] VideoUploadDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.VideoUrl))
                {
                    return BadRequest("Video URL is required");
                }

                var analysis = await _videoAnalysisService.StartVideoAnalysisAsync(dto.VideoUrl, dto.MatchId);
                return Ok(new VideoAnalysisResponse
                {
                    Id = analysis.Id,
                    VideoUrl = analysis.VideoUrl,
                    Status = analysis.Status,
                    CreatedAt = analysis.CreatedAt,
                    Events = new List<DetectedEventDto>()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error uploading video: {ex.Message}");
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("status/{videoId}")]
        public async Task<IActionResult> GetAnalysisStatus(string videoId)
        {
            try
            {
                var analysis = await _videoAnalysisService.GetAnalysisStatusAsync(videoId);
                if (analysis == null)
                {
                    return NotFound("Video analysis not found");
                }

                return Ok(new VideoAnalysisResponse
                {
                    Id = analysis.Id,
                    VideoUrl = analysis.VideoUrl,
                    Status = analysis.Status,
                    CreatedAt = analysis.CreatedAt,
                    Events = analysis.DetectedEvents.Select(e => new DetectedEventDto
                    {
                        EventType = e.EventType,
                        Weapon = e.Weapon,
                        Team = e.Team,
                        Player = e.Player,
                        Target = e.Target,
                        Timestamp = e.Timestamp,
                        Confidence = e.Confidence
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting analysis status: {ex.Message}");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        [HttpGet("match/{matchId}")]
        public async Task<IActionResult> GetAnalysesByMatch(int matchId)
        {
            try
            {
                var analyses = await _mongoService.GetVideoAnalysesByMatchIdAsync(matchId);
                return Ok(analyses.Select(a => new VideoAnalysisResponse
                {
                    Id = a.Id,
                    VideoUrl = a.VideoUrl,
                    Status = a.Status,
                    CreatedAt = a.CreatedAt,
                    Events = a.DetectedEvents.Select(e => new DetectedEventDto
                    {
                        EventType = e.EventType,
                        Weapon = e.Weapon,
                        Team = e.Team,
                        Player = e.Player,
                        Target = e.Target,
                        Timestamp = e.Timestamp,
                        Confidence = e.Confidence
                    }).ToList()
                }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting analyses by match: {ex.Message}");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("train")]
        public async Task<IActionResult> TrainModel([FromBody] MLTrainingRequest request)
        {
            try
            {
                await _mlService.TrainModelAsync(request.Samples);
                return Ok(new { Message = "Model training started" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error training model: {ex.Message}");
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("model/status")]
        public async Task<IActionResult> GetModelStatus()
        {
            try
            {
                var isTrained = await _mlService.IsModelTrainedAsync();
                return Ok(new { IsTrained = isTrained });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting model status: {ex.Message}");
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}

