namespace Scorer.Model
{
    public class Match
    {
        public int Matchid { get; set; }
        public string MatchName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Tournamentid { get; set; } = string.Empty;
        public Tournament? Tournament { get; set; }
        public string Gameid { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public Game? Game { get; set; }
        // Team relationships
        public List<Team> Teams { get; set; } = new List<Team>();
        // Player relationships
        public List<PlayerScore> PlayerScores { get; set; } = new List<PlayerScore>();
        public List<Player> Players { get; set; } = new List<Player>();
    }
}
