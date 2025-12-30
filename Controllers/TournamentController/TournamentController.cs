using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scorer.Services;

namespace Scorer.Controllers
{
    [ApiController]
    [Route("api/tournament")]
    public class TournamentController : ControllerBase
    {
        private readonly ITournamentService _service;

        public TournamentController(ITournamentService service)
        {
            _service = service;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllTournaments()
        {
            var tournaments = await _service.GetAllTournamentsAsync();
            return Ok(tournaments);
        }
        
        [HttpPost]
        public async Task<IActionResult> CreateTournament([FromBody] Dtos.CreateTournamentDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateTournamentAsync(request);
            if (result == null)
                return BadRequest("Failed to create tournament");

            return Ok(result);
        }

    }


}