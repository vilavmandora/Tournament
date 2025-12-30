using Scorer.Model;

namespace Scorer.Services.ML
{
    public interface IGameEventMLService
    {
        Task<DetectedEvent?> DetectEventAsync(byte[] imageData, double timestamp);
        Task TrainModelAsync(List<Dtos.TrainingSample> samples);
        Task<bool> IsModelTrainedAsync();
    }
}

