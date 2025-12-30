namespace Scorer.Model
{

    public class Player
    {
        public int PlayerId { get; set; }

        // BASIC INFO
        public string PlayerName { get; set; } = string.Empty;
        public string PlayerEmail { get; set; } = string.Empty;

        // AUTH
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Player";

        // TEAM (ONE PLAYER → ONE TEAM)
        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;

        // SCORES (PLAYER → MANY MATCHES)
        public List<PlayerScore> PlayerScores { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}