using Microsoft.AspNetCore.Mvc;
// Only for testing middlewares 

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        // Public route (no auth required by middleware list)
        [HttpGet("public")]
        public IActionResult Public() => Ok(new { message = "public ok" });

        // Route that throws to test exception middleware
        [HttpGet("throw")]
        public IActionResult Throw() => throw new Exception("Test exception");
    }
}
