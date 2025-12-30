namespace Scorer.Model
{

    public class Game
    {
        public int Gameid { get; set; }
        public string GameName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        // public string Link { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public List<Match> Matches { get; set; } = new List<Match>();
        public List<Tournament> Tournaments { get; set; } = new List<Tournament>();
        public List<Team> Teams { get; set; } = new List<Team>();
        public List<Player> Players { get; set; } = new List<Player>();
        public List<PlayerScore> PlayerScores { get; set; } = new List<PlayerScore>();
    }



}