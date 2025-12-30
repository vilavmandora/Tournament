namespace Scorer.Model
{
    public class Tournament
    {
        public int Tournamentid { get; set; }
        public required string TournamentName { get; set; }
        public string Type { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "upcoming"; // upcoming, active, completed
        public int GameId { get; set; }
        public int TeamId { get; set; }
        public Game? Game { get; set; }
        public List<Match> Matches { get; set; } = new List<Match>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}