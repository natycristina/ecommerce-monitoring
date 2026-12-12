using Microsoft.AspNetCore.Mvc;

namespace MegaStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            application = "Mega Store",
            timestamp = DateTime.UtcNow
        });
    }
}