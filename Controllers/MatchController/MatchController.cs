using Microsoft.AspNetCore.Mvc;
using Scorer.Dtos;
using Scorer.Services;

namespace Scorer.Controllers.MatchController
{
    [ApiController]
    [Route("api/admin")]
    public class MatchController : ControllerBase
    {
        private readonly IMatchService _services;

        public MatchController(IMatchService services)
        {
            _services = services;
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateMatchAsync([FromBody] CreateMatchDto Dtos)
        {
            var result = await _services.CreateMatchAsync(Dtos);
            return Ok(result);
        }

    }

}
