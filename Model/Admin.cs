namespace Scorer.Model
{
    public class Admin
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public string Role { get; set; } = "Admin";
        public List<Team> Teams { get; set; } = new List<Team>();
        public List<Game> Games { get; set; } = new List<Game>();
        public List<Match> Matches { get; set; } = new List<Match>();
        public List<Player> Players { get; set; } = new List<Player>();
        public List<PlayerScore> PlayerScores { get; set; } = new List<PlayerScore>();
    }
}