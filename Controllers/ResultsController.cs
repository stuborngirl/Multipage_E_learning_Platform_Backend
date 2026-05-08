using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Services.Interfaces;

namespace Multipage_elerning_platform_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultsController : ControllerBase
    {
        private readonly IResultService _resultService;

        public ResultsController(IResultService resultService)
        {
            _resultService = resultService;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<ResultDto>>> GetResults(int userId)
        {
            var results = await _resultService.GetByUserIdAsync(userId);
            return Ok(results);
        }
    }
}