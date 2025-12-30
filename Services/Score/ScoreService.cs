using Microsoft.EntityFrameworkCore;
using Scorer.Data;
using Scorer.Dtos;
using Scorer.Model;
using Scorer.Services.LiveScore;
using System.Security.Cryptography;
using System.Text;

namespace Scorer.Services
{
    public class ScoreService : IScoreService
    {
        private readonly AppDbContext _context;
        private readonly ILiveScoreService _liveScoreService;

        public ScoreService(AppDbContext context, ILiveScoreService liveScoreService)
        {
            _context = context;
            _liveScoreService = liveScoreService;
        }


        public async Task<Player?> CreatePlayerAsync(CreatePlayerDto dto)
        {
            var exists = await _context.Player
                .AnyAsync(p => p.PlayerEmail == dto.PlayerEmail);

            if (exists)
                return null;

            var player = new Player
            {
                PlayerName = dto.PlayerName,
                PlayerEmail = dto.PlayerEmail,
                PasswordHash = HashPassword(dto.Password),
                TeamId = dto.TeamId,
                Role = "Player",
                CreatedAt = DateTime.UtcNow
            };

            _context.Player.Add(player);
            await _context.SaveChangesAsync();

            return player;
        }


        public async Task<Player?> GetPlayerByIdAsync(int playerId)
        {
            return await _context.Player
                .Include(p => p.PlayerScores)
                .FirstOrDefaultAsync(p => p.PlayerId == playerId);
        }


        public async Task<List<Player>> GetAllPlayersAsync()
        {
            return await _context.Player
                .Include(p => p.Team)
                .ToListAsync();
        }

        public async Task UpdatePlayerScoreAsync(UpdatePlayerScoreDto dto)
        {
            // Validate existence
            var playerExists = await _context.Player.AnyAsync(p => p.PlayerId == dto.PlayerId);
            if (!playerExists) throw new Exception($"Player with ID {dto.PlayerId} not found.");

            var matchExists = await _context.Match.AnyAsync(m => m.Matchid == dto.MatchId);
            if (!matchExists) throw new Exception($"Match with ID {dto.MatchId} not found.");

            var tournamentExists = await _context.Tournament.AnyAsync(t => t.Tournamentid == dto.TournamentId);
            if (!tournamentExists) throw new Exception($"Tournament with ID {dto.TournamentId} not found.");

            var score = await _context.PlayerScore.FirstOrDefaultAsync(ps =>
                ps.PlayerId == dto.PlayerId &&
                ps.MatchId == dto.MatchId &&
                ps.TournamentId == dto.TournamentId);

            if (score == null)
            {
                score = new PlayerScore
                {
                    PlayerId = dto.PlayerId,
                    MatchId = dto.MatchId,
                    TournamentId = dto.TournamentId,
                    Score = dto.Score
                };

                _context.PlayerScore.Add(score);
            }
            else
            {
                score.Score = dto.Score;
                score.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            // Broadcast the score update to all clients watching this match
            await _liveScoreService.BroadcastScoreUpdateAsync(dto.MatchId, dto);
        }


        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }
    }
}
