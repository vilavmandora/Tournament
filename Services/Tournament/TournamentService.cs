using Microsoft.EntityFrameworkCore;
using Scorer.Data;
using Scorer.Dtos;
using Scorer.Model;
using System.Linq;

namespace Scorer.Services
{
    public class TournamentService : ITournamentService
    {
        private readonly AppDbContext _context;

        public TournamentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TournamentResponseDto?> CreateTournamentAsync(CreateTournamentDto Dtos)
        {
            // Create Tournament entity
            var tournament = new Scorer.Model.Tournament
            {
                TournamentName = Dtos.TournamentName,
                StartDate = Dtos.StartDate,
                EndDate = Dtos.EndDate,
                GameId = Dtos.GameId,
                TeamId = Dtos.TeamId,
                Status = Dtos.Status
            };

            _context.Tournament.Add(tournament);
            await _context.SaveChangesAsync();

            return new TournamentResponseDto
            {
                TournamentId = tournament.Tournamentid,
                TournamentName = tournament.TournamentName,
                Status = tournament.Status,
                StartDate = tournament.StartDate,
                EndDate = tournament.EndDate
            };
        }

        public async Task<List<Game>> GetAllGamesAsync()
        {
            return await _context.Games.ToListAsync();
        }

        public async Task<Game?> GetGameByIdAsync(int gameId)
        {
            return await _context.Games.FindAsync(gameId);
        }

        public async Task<List<TournamentResponseDto>> GetAllTournamentsAsync()
        {
            var tournaments = await _context.Tournament
                .ToListAsync();

            return tournaments.Select(t => new TournamentResponseDto
            {
                TournamentId = t.Tournamentid,
                TournamentName = t.TournamentName,
                Status = t.Status,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                GameId = t.GameId,
            }).ToList();
        }
    }
}
