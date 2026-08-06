using Microsoft.AspNetCore.Mvc;

namespace CommandsService.Controllers
{
    [ApiController]
    [Route("api/c/[controller]")]
    public class PlatformsController : ControllerBase
    {
        public PlatformsController()
        {
        }
        [HttpPost]
        public async Task<IActionResult> GetCommandsForPlatform(int platformId)
        {
            // Implementation for retrieving commands for a specific platform
            return Ok();    
        }

    }
}
