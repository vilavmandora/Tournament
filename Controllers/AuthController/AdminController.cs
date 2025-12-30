using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scorer.Dtos;
using Scorer.Services.AdminSvc;
using System.Security.Claims;

namespace Scorer.Controllers.AdminController
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _service;

        public AdminController(IAdminService service)
        {
            _service = service;
        }

        // REGISTER
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAdminAsync([FromBody] AdminRegisterRequest request)
        {
            var result = await _service.RegisterAdminAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // LOGIN
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] AdminLoginRequest request)
        {
            var result = await _service.LoginAsync(request);
            return result.Success ? Ok(result) : Unauthorized(result);
        }

        // GET OWN DETAILS (TOKEN REQUIRED)
        [Authorize(Roles = "Admin")]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            // Read AdminId from JWT token
            var adminIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(adminIdClaim))
                return Unauthorized("Invalid token");

            if (!int.TryParse(adminIdClaim, out int adminId))
                return Unauthorized("Invalid Admin ID in token");

            var admin = await _service.GetAdminByIdAsync(adminId);

            if (admin == null)
                return NotFound("Admin not found");

            return Ok(admin);
        }
    }
}
