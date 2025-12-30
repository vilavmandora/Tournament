namespace Scorer.Dtos
{
    public class VideoUploadDto
    {
        public string VideoUrl { get; set; } = string.Empty; // YouTube URL
        public int MatchId { get; set; }
    }

    public class VideoAnalysisResponse
    {
        public int Id { get; set; }
        public string VideoUrl { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<DetectedEventDto> Events { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class DetectedEventDto
    {
        public string EventType { get; set; } = string.Empty;
        public string? Weapon { get; set; }
        public string? Team { get; set; }
        public string? Player { get; set; }
        public string? Target { get; set; }
        public double Timestamp { get; set; }
        public double Confidence { get; set; }
    }

    public class MLTrainingRequest
    {
        public List<TrainingSample> Samples { get; set; } = new();
    }

    public class TrainingSample
    {
        public string ImagePath { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty; // Gun type, Grenade type, etc.
        public Dictionary<string, object>? Metadata { get; set; }
    }
}

