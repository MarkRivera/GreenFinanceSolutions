using GreenFinanceSolutions.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GreenFinanceSolutions.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HealthCheckController : ControllerBase
{
    private readonly JournalContext _db;
    
    public HealthCheckController(JournalContext context)
    {
        _db = context;
    }
    
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        if (await _db.Database.CanConnectAsync())
        {
            return Ok(new { status = "healthy" });            
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new { status = "unhealthy", reason = "Database not available" });
    }
}