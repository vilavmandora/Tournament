using Microsoft.EntityFrameworkCore;
using Scorer.Data;
using Scorer.Dtos;
using Scorer.Model;
using System.Security.Cryptography;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;


namespace Scorer.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public PlayerService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // REGISTER PLAYER (LOGIN READY)

        public async Task<RegisterResponse> RegisterPlayerAsync(CreatePlayerDto request)
        {
            if (string.IsNullOrWhiteSpace(request.PlayerName) ||
                string.IsNullOrWhiteSpace(request.PlayerEmail) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = "Invalid player details"
                };
            }

            var exists = await _context.Player
                .AnyAsync(p => p.PlayerEmail == request.PlayerEmail);

            if (exists)
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = "Player already exists"
                };
            }

            var player = new Player
            {
                PlayerName = request.PlayerName,
                PlayerEmail = request.PlayerEmail,
                PasswordHash = HashPassword(request.Password),
                TeamId = request.TeamId,
                Role = "Player"
            };

            _context.Player.Add(player);
            await _context.SaveChangesAsync();

            return new RegisterResponse
            {
                Success = true,
                Message = "Player registered successfully",
                Playerid = player.PlayerId
            };
        }

        // CREATE PLAYER (ADMIN SIDE)

        public async Task<PlayerResponseDto> CreatePlayerAsync(CreatePlayerDto dto)
        {
            var player = new Player
            {
                PlayerName = dto.PlayerName,
                PlayerEmail = dto.PlayerEmail,
                TeamId = dto.TeamId,
                PasswordHash = HashPassword(dto.Password),
                Role = "Player"
            };

            _context.Player.Add(player);
            await _context.SaveChangesAsync();

            var team = await _context.Team.FindAsync(player.TeamId);

            return new PlayerResponseDto
            {
                PlayerId = player.PlayerId,
                PlayerName = player.PlayerName,
                PlayerEmail = player.PlayerEmail,
                TeamId = player.TeamId,
                TeamName = team?.Teamname ?? ""
            };
        }


        // GET PLAYERS BY TEAM

        public async Task<List<PlayerResponseDto>> GetPlayersByTeamAsync(int teamId)
        {
            return await _context.Player
                .Where(p => p.TeamId == teamId)
                .Select(p => new PlayerResponseDto
                {
                    PlayerId = p.PlayerId,
                    PlayerName = p.PlayerName,
                    PlayerEmail = p.PlayerEmail,
                    TeamId = p.TeamId,
                    TeamName = p.Team.Teamname
                })
                .ToListAsync();
        }

        // LOGIN
        public async Task<LoginResponse> LoginPlayerAsync(LoginRequest request)
        {
            var player = await _context.Player
                .FirstOrDefaultAsync(p => p.PlayerName == request.PlayerName || p.PlayerEmail == request.PlayerName);

            if (player == null || !Verify(request.Password, player.PasswordHash))
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid player name or password"
                };
            }

            var token = GenerateToken(player);

            return new LoginResponse
            {
                Success = true,
                Message = "Login successful",
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };
        }

        private bool Verify(string password, string hash)
        {
            return HashPassword(password) == hash;
        }

        private string GenerateToken(Player player)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "defaultkey"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, player.PlayerId.ToString()),
                new Claim(ClaimTypes.Name, player.PlayerEmail),
                new Claim(ClaimTypes.Role, "Player")
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        
        // PASSWORD HASHING

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public async Task<PlayerResponseDto> UpdatePlayerAsync(int id, CreatePlayerDto dto)
        {
            var player = await _context.Player.FindAsync(id);
            if (player == null) return null;

            player.PlayerName = dto.PlayerName;
            player.PlayerEmail = dto.PlayerEmail;
            player.TeamId = dto.TeamId;
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                player.PasswordHash = HashPassword(dto.Password);
            }

            await _context.SaveChangesAsync();

            var team = await _context.Team.FindAsync(player.TeamId);
            return new PlayerResponseDto
            {
                PlayerId = player.PlayerId,
                PlayerName = player.PlayerName,
                PlayerEmail = player.PlayerEmail,
                TeamId = player.TeamId,
                TeamName = team?.Teamname ?? ""
            };
        }

        public async Task<bool> DeletePlayerAsync(int id)
        {
            var player = await _context.Player.FindAsync(id);
            if (player == null) return false;

            _context.Player.Remove(player);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
