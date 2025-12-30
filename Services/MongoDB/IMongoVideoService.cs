using Scorer.Model;

namespace Scorer.Services.MongoDB
{
    public interface IMongoVideoService
    {
        Task<VideoAnalysis> CreateVideoAnalysisAsync(VideoAnalysis analysis);
        Task<VideoAnalysis?> GetVideoAnalysisAsync(string videoId);
        Task<List<VideoAnalysis>> GetVideoAnalysesByMatchIdAsync(int matchId);
        Task UpdateVideoAnalysisAsync(VideoAnalysis analysis);
        Task<List<DetectedEvent>> GetEventsByVideoIdAsync(string videoId);
    }
}

