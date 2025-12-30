using Scorer.Dtos;
using Scorer.Model;

namespace Scorer.Services
{
    public interface IMatchService
    {

        // Task<Match?> CreateLiveMatchAsync(CreateGameMatchDto createMatchDto);
        Task<Scorer.Model.Match?> CreateMatchAsync(CreateMatchDto Dtos);

        Task<List<Scorer.Model.Match>> GetActiveMatchesAsync();
        Task<List<Scorer.Model.Match>> GetAllMatchesAsync();
        Task<Scorer.Model.Match?> GetMatchByIdAsync(int matchId);
        Task<List<GameEventDto>> GetRecentEventsAsync(int matchId, int count = 10);
        Task<LiveMatchDto?> GetLiveMatchAsync(int matchId);
        Task<bool> UpdateMatchStatusAsync(int matchId, string status, int minute = 0);
        Task<bool> StartAutoScoreAsync(int matchId);
        Task<bool> StopAutoScoreAsync(int matchId);
        Task<bool> DeleteMatchAsync(int matchId);
    }
}
