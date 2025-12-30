using Scorer.Dtos;
using Scorer.Model;

namespace Scorer.Services
{
    public interface ITeamService
    {
        Task<TeamResponseDto> CreateTeamAsync(CreateTeamDto Dtos);
        Task<List<TeamResponseDto>> GetAllTeamsAsync();
        Task<TeamResponseDto> GetTeamByIdAsync(int teamId);

    }
}
