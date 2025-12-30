namespace Scorer.Model
{
    public class PlayerScore
    {
        public int PlayerScoreId { get; set; }

        public int PlayerId { get; set; }
        public Player Player { get; set; } = null!;

        public int MatchId { get; set; }
        public Match Match { get; set; } = null!;

        public int TournamentId { get; set; }
        public Tournament Tournament { get; set; } = null!;

        public int Score { get; set; } = 0;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
