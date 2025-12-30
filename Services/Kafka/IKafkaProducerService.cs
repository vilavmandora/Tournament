using Scorer.Model;

namespace Scorer.Services.Kafka
{
    public interface IKafkaProducerService
    {
        Task ProduceVideoProcessingJobAsync(VideoProcessingJob job);
        Task ProduceGameEventAsync(DetectedEvent gameEvent);
    }
}

