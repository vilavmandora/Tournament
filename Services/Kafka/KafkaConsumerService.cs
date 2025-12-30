using Confluent.Kafka;
using Scorer.Model;
using Scorer.Services.Video;
using System.Text.Json;
using Microsoft.Extensions.Hosting;

namespace Scorer.Services.Kafka
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<KafkaConsumerService> _logger;
        private readonly string _videoProcessingTopic;

        private bool _kafkaAvailable = false;

        public KafkaConsumerService(
            IConfiguration configuration,
            IServiceProvider serviceProvider,
            ILogger<KafkaConsumerService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _videoProcessingTopic = configuration["Kafka:VideoProcessingTopic"] ?? "video-processing";

            var bootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092";
            var groupId = configuration["Kafka:ConsumerGroupId"] ?? "video-processor-group";

            var config = new ConsumerConfig
            {
                BootstrapServers = bootstrapServers,
                GroupId = groupId,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false,
                SocketTimeoutMs = 5000,
                SessionTimeoutMs = 10000
            };

            try
            {
                _consumer = new ConsumerBuilder<string, string>(config).Build();
                _kafkaAvailable = true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Kafka consumer initialization failed. Video processing will be disabled.");
                _kafkaAvailable = false;
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_kafkaAvailable || _consumer == null)
            {
                _logger.LogWarning("Kafka not available. Video processing will be disabled.");
                _logger.LogWarning("To enable video processing, start Kafka: docker-compose up -d kafka zookeeper");
                // Keep the service running but do nothing
                while (!stoppingToken.IsCancellationRequested)
                {
                    await Task.Delay(60000, stoppingToken); // Wait 1 minute and check again
                }
                return;
            }

            // Try to connect to Kafka, but don't fail if it's not available
            try
            {
                _consumer.Subscribe(_videoProcessingTopic);
                _logger.LogInformation($"Kafka consumer started, subscribed to {_videoProcessingTopic}");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Kafka not available. Video processing will be disabled. Error: {ex.Message}");
                _logger.LogWarning("To enable video processing, start Kafka: docker-compose up -d kafka zookeeper");
                return; // Exit gracefully if Kafka is not available
            }

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var result = _consumer.Consume(TimeSpan.FromSeconds(5)); // Use timeout to allow cancellation
                        if (result?.Message?.Value != null)
                        {
                            await ProcessMessageAsync(result.Message.Value);
                            _consumer.Commit(result);
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        // Check if it's a local error (timeout, connection issues) - these are OK if Kafka isn't running
                        if (ex.Error.IsLocalError)
                        {
                            // Timeout or connection error - just continue
                            continue;
                        }
                        _logger.LogWarning(ex, $"Kafka error: {ex.Message}");
                        // Wait before retrying
                        await Task.Delay(10000, stoppingToken);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Kafka consumer stopping...");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Kafka consumer error: {ex.Message}. Video processing disabled.");
            }
            finally
            {
                try
                {
                    _consumer?.Close();
                }
                catch { }
            }
        }

        private async Task ProcessMessageAsync(string messageJson)
        {
            try
            {
                var job = JsonSerializer.Deserialize<VideoProcessingJob>(messageJson);
                if (job == null) return;

                _logger.LogInformation($"Processing video job: {job.JobId}");

                using var scope = _serviceProvider.CreateScope();
                var videoAnalysisService = scope.ServiceProvider.GetRequiredService<IVideoAnalysisService>();

                await videoAnalysisService.ProcessVideoAsync(job);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing Kafka message: {ex.Message}");
            }
        }

        public override void Dispose()
        {
            _consumer?.Dispose();
            base.Dispose();
        }
    }
}

