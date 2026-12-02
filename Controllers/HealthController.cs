using Microsoft.AspNetCore.Mvc;
using MapApplication.Api.Data;

namespace MapApplication.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly MongoDbContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        MongoDbContext context,
        ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            message = "Map Application API is running"
        });
    }

    [HttpGet("database")]
    public async Task<IActionResult> CheckDatabase(
        CancellationToken cancellationToken)
    {
        try
        {
            await _context.PingAsync(cancellationToken);

            return Ok(new
            {
                status = "Healthy",
                database = "MongoDB",
                connected = true
            });
        }
        catch (Exception ex)
            when (ex is not OperationCanceledException)
        {
            _logger.LogError(
                ex,
                "MongoDB connection check failed"
            );

            return StatusCode(503, new
            {
                status = "Unhealthy",
                database = "MongoDB",
                connected = false
            });
        }
    }
}