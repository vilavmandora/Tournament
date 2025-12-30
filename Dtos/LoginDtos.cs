namespace Scorer.Dtos
{
    public class LoginRequest
    {
        public required string PlayerName { get; set; }
        public required string Password { get; set; }
    }

    public class AdminLoginRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    public class RegisterRequest
    {
        public required string PlayerName { get; set; }
        public required string PlayerEmail { get; set; }
        public required string Password { get; set; }
    }

    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public int Playerid { get; set; }
        public string? Token { get; set; }
    }
}