using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scorer.Dtos;
using Scorer.Services;
using System.Security.Claims;

namespace Scorer.Controllers.PlayerController
{
    [ApiController]
    [Route("api/player")]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _service;

        public PlayerController(IPlayerService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterPlayer([FromBody] CreatePlayerDto request)
        {
            var result = await _service.RegisterPlayerAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> LoginPlayer([FromBody] LoginRequest request)
        {
            var result = await _service.LoginPlayerAsync(request);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("create")]
        public async Task<IActionResult> CreatePlayer([FromBody] CreatePlayerDto dto)
        {
            var player = await _service.CreatePlayerAsync(dto);
            return Ok(player);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("team/{teamId}")]
        public async Task<IActionResult> GetPlayersByTeam(int teamId)
        {
            var players = await _service.GetPlayersByTeamAsync(teamId);
            return Ok(players);
        }


        [Authorize(Roles = "Player")]
        [HttpGet("me")]
        public IActionResult GetMyProfile()
        {
            var playerIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(playerIdClaim))
                return Unauthorized("Invalid token");

            return Ok(new
            {
                PlayerId = int.Parse(playerIdClaim),
                Email = User.Identity?.Name,
                Role = "Player"
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlayer(int id, [FromBody] CreatePlayerDto dto)
        {
            var updatedPlayer = await _service.UpdatePlayerAsync(id, dto);
            if (updatedPlayer == null) return NotFound();
            return Ok(updatedPlayer);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer(int id)
        {
            var result = await _service.DeletePlayerAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
