using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scorer.Dtos;
using Scorer.Services;

namespace Scorer.Controllers.TeamController
{
    [ApiController]
    [Route("api/team")]
    public class TeamController : ControllerBase
    {
        private readonly ITeamService _service;

        public TeamController(ITeamService service)
        {
            _service = service;
        }

        // CREATE TEAM
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateTeam([FromBody] CreateTeamDto dto)
        {
            var result = await _service.CreateTeamAsync(dto);
            return Ok(result);
        }

        // GET ALL TEAMS (for dropdown selection)
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllTeams()
        {
            return Ok(await _service.GetAllTeamsAsync());
        }
    }
}
