using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;
using Scorer.Model;
using System.Drawing;
using System.Drawing.Imaging;

namespace Scorer.Services.ML
{
    public class GameEventMLService : IGameEventMLService
    {
        private readonly MLContext _mlContext;
        private readonly ITransformer? _model;
        private readonly string _modelPath;
        private readonly ILogger<GameEventMLService> _logger;

        public class ImageData
        {
            [LoadColumn(0)]
            public string ImagePath { get; set; } = string.Empty;

            [LoadColumn(1)]
            public string Label { get; set; } = string.Empty;
        }

        public class ImagePrediction
        {
            [ColumnName("Score")]
            public float[] Score { get; set; } = Array.Empty<float>();

            [ColumnName("PredictedLabel")]
            public string PredictedLabel { get; set; } = string.Empty;
        }

        public GameEventMLService(IConfiguration configuration, ILogger<GameEventMLService> logger)
        {
            _mlContext = new MLContext(seed: 0);
            _logger = logger;
            _modelPath = Path.Combine(Directory.GetCurrentDirectory(), "MLModels", "GameEventModel.zip");

            // Try to load existing model
            if (File.Exists(_modelPath))
            {
                try
                {
                    _model = _mlContext.Model.Load(_modelPath, out var modelInputSchema);
                    _logger.LogInformation("ML Model loaded successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to load existing ML model, will train new one");
                }
            }
        }

        public async Task<DetectedEvent?> DetectEventAsync(byte[] imageData, double timestamp)
        {
            if (_model == null)
            {
                _logger.LogWarning("ML Model not trained yet");
                return null;
            }

            try
            {
                // Convert byte array to image and preprocess
                using var ms = new MemoryStream(imageData);
                using var image = Image.FromStream(ms);
                var processedImage = PreprocessImage(image);

                // Create prediction engine
                var predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(_model);

                // Create temporary file for prediction
                var tempPath = Path.GetTempFileName() + ".jpg";
                processedImage.Save(tempPath, ImageFormat.Jpeg);

                try
                {
                    var imageDataInput = new ImageData { ImagePath = tempPath, Label = "" };
                    var prediction = predictionEngine.Predict(imageDataInput);

                    // Parse prediction to extract event details
                    var eventType = ParseEventType(prediction.PredictedLabel);
                    var confidence = prediction.Score?.Max() ?? 0f;

                    if (confidence < 0.5f) // Low confidence threshold
                    {
                        return null;
                    }

                    return new DetectedEvent
                    {
                        EventType = eventType.Type,
                        Weapon = eventType.Weapon,
                        Team = eventType.Team,
                        Timestamp = timestamp,
                        Confidence = confidence
                    };
                }
                finally
                {
                    if (File.Exists(tempPath))
                        File.Delete(tempPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error detecting event: {ex.Message}");
                return null;
            }
        }

        public async Task TrainModelAsync(List<Dtos.TrainingSample> samples)
        {
            try
            {
                _logger.LogInformation($"Training ML model with {samples.Count} samples");

                // Prepare training data
                var trainingData = new List<ImageData>();
                foreach (var sample in samples)
                {
                    if (File.Exists(sample.ImagePath))
                    {
                        trainingData.Add(new ImageData
                        {
                            ImagePath = sample.ImagePath,
                            Label = sample.Label
                        });
                    }
                }

                if (trainingData.Count == 0)
                {
                    _logger.LogWarning("No valid training samples found");
                    return;
                }

                // Load images
                var dataView = _mlContext.Data.LoadFromEnumerable(trainingData);
                var imageData = _mlContext.Transforms.Conversion.MapValueToKey("Label", "Label")
                    .Append(_mlContext.Transforms.LoadRawImageBytes("ImageBytes", null, "ImagePath"))
                    .Append(_mlContext.Transforms.LoadImages("Image", null, "ImagePath"))
                    .Append(_mlContext.Transforms.ResizeImages("Image", 224, 224))
                    .Append(_mlContext.Transforms.ExtractPixels("Pixels", "Image"))
                    .Append(_mlContext.Transforms.Conversion.MapKeyToValue("Label", "Label"))
                    .Fit(dataView)
                    .Transform(dataView);

                // Train model using ImageClassification
                var pipeline = _mlContext.MulticlassClassification.Trainers.ImageClassification(
                    labelColumnName: "Label",
                    featureColumnName: "Pixels")
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel", "PredictedLabel"));

                var model = pipeline.Fit(imageData);

                // Save model
                Directory.CreateDirectory(Path.GetDirectoryName(_modelPath)!);
                _mlContext.Model.Save(model, imageData.Schema, _modelPath);
                _logger.LogInformation($"Model trained and saved to {_modelPath}");

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error training model: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> IsModelTrainedAsync()
        {
            await Task.CompletedTask;
            return _model != null && File.Exists(_modelPath);
        }

        private Image PreprocessImage(Image image)
        {
            // Resize to 224x224 for model input
            var resized = new Bitmap(image, 224, 224);
            return resized;
        }

        private (string Type, string? Weapon, string? Team) ParseEventType(string label)
        {
            // Parse label format: "EventType_Weapon_Team" or "EventType"
            var parts = label.Split('_');
            var type = parts[0];
            var weapon = parts.Length > 1 ? parts[1] : null;
            var team = parts.Length > 2 ? parts[2] : null;

            return (type, weapon, team);
        }
    }
}

