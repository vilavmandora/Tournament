using Scorer.Dtos;

namespace Scorer.Services
{
    public interface IPlayerService
    {
        Task<RegisterResponse> RegisterPlayerAsync(CreatePlayerDto request);

        Task<PlayerResponseDto> CreatePlayerAsync(CreatePlayerDto dto);
        Task<List<PlayerResponseDto>> GetPlayersByTeamAsync(int teamId);


        Task<LoginResponse> LoginPlayerAsync(LoginRequest request);
        Task<PlayerResponseDto> UpdatePlayerAsync(int id, CreatePlayerDto dto);
        Task<bool> DeletePlayerAsync(int id);
    }
}
