using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoggingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        private readonly ILogger<DemoController> _logger;
        public DemoController(ILogger<DemoController> logger)
        {
            _logger = logger;
        }
        [HttpGet("test-logging")]

        public IActionResult TestLogging()
        {
            _logger.LogInformation("This is an informational log message from DemoController.");
            _logger.LogWarning("This is a warning log message from DemoController.");
            _logger.LogError("This is an error log message from DemoController.");
            return Ok("Logging test completed. Check your logs for the output.");
        }
    }
}
