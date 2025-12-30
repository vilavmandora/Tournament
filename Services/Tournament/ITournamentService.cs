
using Scorer.Dtos;
using Scorer.Model;

namespace Scorer.Services
{
    public interface ITournamentService
    {
        // Game Management 
        Task<List<Game>> GetAllGamesAsync();
        Task<Game?> GetGameByIdAsync(int gameId);

        // Tournament management
        Task<TournamentResponseDto?> CreateTournamentAsync(CreateTournamentDto Dtos);
        Task<List<TournamentResponseDto>> GetAllTournamentsAsync();
    }
}
