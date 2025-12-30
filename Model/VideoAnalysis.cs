namespace Scorer.Model
{
    public class VideoAnalysis
    {
        public int Id { get; set; }
        public string VideoUrl { get; set; } = string.Empty;
        public string VideoId { get; set; } = string.Empty;
        public int MatchId { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Processing, Completed, Failed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }
        public List<DetectedEvent> DetectedEvents { get; set; } = new();
    }

    public class DetectedEvent
    {
        public int Id { get; set; }
        public int VideoAnalysisId { get; set; }
        public string EventType { get; set; } = string.Empty; // Gun, Grenade, Knock, Kill, Team
        public string? Weapon { get; set; }
        public string? Team { get; set; }
        public string? Player { get; set; }
        public string? Target { get; set; }
        public double Timestamp { get; set; } // Seconds into video
        public double Confidence { get; set; }
        public string? FrameData { get; set; } // Base64 encoded frame
    }

    public class VideoProcessingJob
    {
        public string JobId { get; set; } = Guid.NewGuid().ToString();
        public string VideoUrl { get; set; } = string.Empty;
        public int MatchId { get; set; }
        public string Status { get; set; } = "Queued";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

