using Scorer.Model;

namespace Scorer.Services.Video
{
    public interface IVideoAnalysisService
    {
        Task<VideoAnalysis> StartVideoAnalysisAsync(string videoUrl, int matchId);
        Task ProcessVideoAsync(VideoProcessingJob job);
        Task<VideoAnalysis?> GetAnalysisStatusAsync(string videoId);
    }
}

