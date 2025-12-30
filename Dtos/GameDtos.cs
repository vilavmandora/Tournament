namespace Scorer.Dtos
{
    public class GameDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string GameType { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class GameEventDto
    {
        public int GameId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string EventData { get; set; } = string.Empty;
        public DateTime EventTime { get; set; } = DateTime.UtcNow;

        public int MatchId { get; set; }
        public int PlayerId { get; set; }
        public int? AssistPlayerId { get; set; }
        // public string CardType { get; set; } = string.Empty;
        public int Minute { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string EventDescription { get; set; } = string.Empty;

    }
    public class LiveMatchDto
    {
        public int MatchId { get; set; }
        public int GameId { get; set; }
        public string Team { get; set; } = string.Empty;
        public int PlayerScore { get; set; }
        public int CurrentMinute { get; set; }
        public string MatchStatus { get; set; } = string.Empty;
        public List<LivePlayerDto> Players { get; set; } = new List<LivePlayerDto>();
        public List<GameEventDto> RecentEvents { get; set; } = new List<GameEventDto>();
    }
    public class LivePlayerDto
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public int Scores { get; set; }
        public int Assists { get; set; }
        // public int YellowCards { get; set; }
        // public int RedCards { get; set; }
        public bool IsOnField { get; set; } = true;
    }
    public class MatchEventDto
    {
        public string EventType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Minute { get; set; }
        public DateTime Timestamp { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public string? AssistPlayerName { get; set; }
    }
    public class CreateMatchDto
    {
        public int GameId { get; set; }
        public int TournamentId { get; set; } // Tournament selection
        public int TeamAId { get; set; }
        public int TeamBId { get; set; }
        public List<int> Playerid { get; set; } = new List<int>();
        public bool AutoGenerateScores { get; set; } = false;
        public int Score { get; internal set; }
    }

    public class MatchResponseDto
    {
        public int MatchId { get; set; }
        public string MatchStatus { get; set; }
        public int TeamAId { get; set; }
        public string TeamAName { get; set; }
        public int TeamAScore { get; set; }

        public int TeamBId { get; set; }
        public string TeamBName { get; set; }
        public int TeamBScore { get; set; }

    }

    public class ScoreRequestDto
    {
        public int PlayerId { get; set; }
        public int? AssistPlayerId { get; set; }
        public int Minute { get; set; }
    }
    public class UpdatePlayerScoreDto
    {
        public int PlayerId { get; set; }
        public int MatchId { get; set; }
        public int TournamentId { get; set; }
        public int Score { get; set; }
    }

    public class CardRequestDto
    {
        public int PlayerId { get; set; }
        public string CardType { get; set; } = string.Empty; // "yellow", "red"
        public int Minute { get; set; }
    }
    public class CreateTeamDto
    {

        public string Teamname { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = "football";
        public string Status { get; set; } = "active";
    }
    public class TeamResponseDto
    {
        public int TeamId { get; set; }
        public string Teamname { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class CreatePlayerDto
    {

        public string PlayerName { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public string? PlayerEmail { get; set; }
        public string Password { get; set; } = string.Empty;
    }

    public class PlayerResponseDto
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public string PlayerEmail { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
    }


    public class AdminRegisterRequest
    {
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        // public string Role { get; set; } = "Admin"; // Can be Admin or Player
    }

    public class CreateTournamentDto
    {
        public string TournamentName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "upcoming";
        public int GameId { get; set; }

        public int TeamId { get; set; }
    }
    public class TournamentResponseDto
    {
        public int TournamentId { get; set; }
        public string TournamentName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int GameId { get; set; }
        public List<MatchResponseDto> Matches { get; set; } = new();
    }

}

