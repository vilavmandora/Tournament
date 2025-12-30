using Microsoft.AspNetCore.Mvc;
using Scorer.Dtos;
using Scorer.Services;

namespace Scorer.Controllers.ScoreController
{
    [ApiController]
    [Route("api/score")]
    public class ScoreController : ControllerBase
    {
        private readonly IScoreService _scoreService;

        public ScoreController(IScoreService scoreService)
        {
            _scoreService = scoreService;
        }

        [HttpPost("player")]
        public async Task<IActionResult> CreatePlayer([FromBody] CreatePlayerDto dto)
        {
            var player = await _scoreService.CreatePlayerAsync(dto);

            if (player == null)
                return BadRequest("Player with this email already exists.");

            return Ok(player);
        }


        [HttpGet("player/{id:int}")]
        public async Task<IActionResult> GetPlayerById(int id)
        {
            var player = await _scoreService.GetPlayerByIdAsync(id);

            if (player == null)
                return NotFound("Player not found.");

            return Ok(player);
        }

        [HttpGet("players")]
        public async Task<IActionResult> GetAllPlayers()
        {
            var players = await _scoreService.GetAllPlayersAsync();
            return Ok(players);
        }


        [HttpPost("update")]
        public async Task<IActionResult> UpdatePlayerScore([FromBody] UpdatePlayerScoreDto dto)
        {
            try
            {
                await _scoreService.UpdatePlayerScoreAsync(dto);
                return Ok("Score updated successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating score: {ex.Message} {ex.InnerException?.Message}");
            }
        }
    }
}
