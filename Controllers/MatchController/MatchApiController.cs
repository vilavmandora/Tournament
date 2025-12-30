using Microsoft.AspNetCore.Mvc;
using Scorer.Services;
using Scorer.Dtos;

namespace Scorer.Controllers.MatchController
{
    [ApiController]
    [Route("api/match")]
    public class MatchApiController : ControllerBase
    {
        private readonly IMatchService _services;

        public MatchApiController(IMatchService services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMatchesAsync()
        {
            var result = await _services.GetAllMatchesAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMatchById(int id)
        {
            var result = await _services.GetMatchByIdAsync(id);
            if (result == null)
                return NotFound("Match not found");
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMatchAsync([FromBody] CreateMatchDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _services.CreateMatchAsync(dto);
            return Ok(result);
        }
        [HttpPost("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            var result = await _services.UpdateMatchStatusAsync(id, dto.Status);
            if (!result) return NotFound("Match not found.");
            return Ok(new { Message = "Status updated." });
        }

        [HttpPost("{id}/autoscore/start")]
        public async Task<IActionResult> StartAutoScore(int id)
        {
            var result = await _services.StartAutoScoreAsync(id);
            if (!result) return BadRequest("Auto-score already running or failed to start.");
            return Ok(new { Message = "Auto-score started." });
        }

        [HttpPost("{id}/autoscore/stop")]
        public async Task<IActionResult> StopAutoScore(int id)
        {
            var result = await _services.StopAutoScoreAsync(id);
            if (!result) return BadRequest("Auto-score not running or failed to stop.");
            return Ok(new { Message = "Auto-score stopped." });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatch(int id)
        {
            var result = await _services.DeleteMatchAsync(id);
            if (!result) return NotFound("Match not found or could not be deleted.");
            return Ok(new { Message = "Match deleted successfully." });
        }
    }
}
