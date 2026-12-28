using System.Runtime.Versioning;

namespace MegaStore.WebApi.Controllers;

[ApiController]
[ResourceConsumption("api/database")]
public class DatabaseController : ControllerBase
{
    private readonly AppDbContext _context;

    public DatabaseController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("check")]
    public async Task<IActionResult> Check()
    {
        var canConnect = await _context.Database.CanConnectAsync();

        if (!canConnect)
        {
            return StatusCode(503, new
            {
                status = "Database unavailable"
            });
        }

        return Ok(new
        {
            status = "Database connected",
            database = "mega_store"
        });
    }
}