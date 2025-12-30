using Confluent.Kafka;
using Scorer.Model;
using System.Text.Json;

namespace Scorer.Services.Kafka
{
    public class KafkaProducerService : IKafkaProducerService, IDisposable
    {
        private readonly IProducer<string, string> _producer;
        private readonly ILogger<KafkaProducerService> _logger;
        private readonly string _videoProcessingTopic;
        private readonly string _gameEventsTopic;

        public KafkaProducerService(IConfiguration configuration, ILogger<KafkaProducerService> logger)
        {
            _logger = logger;
            var bootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092";
            _videoProcessingTopic = configuration["Kafka:VideoProcessingTopic"] ?? "video-processing";
            _gameEventsTopic = configuration["Kafka:GameEventsTopic"] ?? "game-events";

            var config = new ProducerConfig
            {
                BootstrapServers = bootstrapServers,
                Acks = Acks.All,
                MessageSendMaxRetries = 3,
                RetryBackoffMs = 1000
            };

            _producer = new ProducerBuilder<string, string>(config).Build();
        }

        public async Task ProduceVideoProcessingJobAsync(VideoProcessingJob job)
        {
            try
            {
                var message = new Message<string, string>
                {
                    Key = job.JobId,
                    Value = JsonSerializer.Serialize(job)
                };

                await _producer.ProduceAsync(_videoProcessingTopic, message);
                _logger.LogInformation($"Video processing job {job.JobId} sent to Kafka");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Kafka not available. Video processing job {job.JobId} will be processed directly. Error: {ex.Message}");
                // Don't throw - allow fallback to direct processing
            }
        }

        public async Task ProduceGameEventAsync(DetectedEvent gameEvent)
        {
            try
            {
                var message = new Message<string, string>
                {
                    Key = gameEvent.Id.ToString(),
                    Value = JsonSerializer.Serialize(gameEvent)
                };

                await _producer.ProduceAsync(_gameEventsTopic, message);
                _logger.LogInformation($"Game event {gameEvent.EventType} sent to Kafka");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Kafka not available. Game event {gameEvent.EventType} not published. Error: {ex.Message}");
                // Don't throw - allow app to continue without Kafka
            }
        }

        public void Dispose()
        {
            _producer?.Dispose();
        }
    }
}

