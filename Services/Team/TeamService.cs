using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scorer.Data;
using Scorer.Dtos;
using Scorer.Model;

namespace Scorer.Services
{
    public class TeamService : ITeamService
    {
        private readonly AppDbContext _context;

        public TeamService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TeamResponseDto> CreateTeamAsync(CreateTeamDto Dtos)
        {
            //Create Team
            var team = new Team
            {
                Teamname = Dtos.Teamname,
                Description = Dtos.Description,
                Status = Dtos.Status,
                Type = Dtos.Type
            };

            _context.Team.Add(team);
            await _context.SaveChangesAsync();
            return new TeamResponseDto
            {
                TeamId = team.TeamId,
                Teamname = team.Teamname,
                Status = team.Status,

            };
        }
        public async Task<List<TeamResponseDto>> GetAllTeamsAsync()
        {
            return await _context.Team
                .Select(t => new TeamResponseDto
                {
                    TeamId = t.TeamId,
                    Teamname = t.Teamname,
                    Status = t.Status
                })
                .ToListAsync();
        }

        public async Task<TeamResponseDto> GetTeamByIdAsync(int teamId)
        {
            var team = await _context.Team.FindAsync(teamId);
            if (team == null) return null;

            return new TeamResponseDto
            {
                TeamId = team.TeamId,
                Teamname = team.Teamname,
                Status = team.Status
            };
        }


    }
}
