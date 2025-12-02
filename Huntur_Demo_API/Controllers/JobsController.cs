using Huntur_Demo_API.Models;
using Huntur_Demo_API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Threading.Tasks;

namespace Huntur_Demo_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly OxylabsService _oxyService;

        public JobsController(OxylabsService oxyService)
        {
            _oxyService = oxyService;
        }

        public string zc_placeholder;
        [HttpPost("search")]
        public async Task<IActionResult> SearchJobs([FromBody] Info_request request)
        {
            if (string.IsNullOrWhiteSpace(request.ZipCode))
                return BadRequest("Query cannot be empty.");
            else
            { zc_placeholder = request.ZipCode; }
            var result = await _oxyService.RunJobSearchAsync(zc_placeholder);
            return Ok(result);
        }
    }

}


