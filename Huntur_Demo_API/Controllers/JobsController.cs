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
            OxylabsService _oxyService;
            _oxyService = oxyService;
        }
        public string zc_placeholder;
        /// <summary>
        /// Runs a job search using Oxylabs and returns the raw results.
        /// </summary>
        [HttpPost("search")]
        public async Task<IActionResult> SearchJobs(JobsController a)
        {
            //if (string.IsNullOrWhiteSpace(request.ZipCode))
            //    return BadRequest("Query cannot be empty.");
            //else
            //{ zc_placeholder = request.ZipCode; }

            var result = a._oxyService;
            //var result = await oxyService.Main();

            return Ok(result);
        }
    }
}


