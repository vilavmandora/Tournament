using Scorer.Dtos;
using Scorer.Model;

namespace Scorer.Services
{
    public interface IScoreService
    {
        Task<Player?> CreatePlayerAsync(CreatePlayerDto Dtos);
        Task<Player?> GetPlayerByIdAsync(int playerId);
        Task<List<Player>> GetAllPlayersAsync();
        Task UpdatePlayerScoreAsync(UpdatePlayerScoreDto dto);

    }
}


