using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CycleStore.Web.Controllers;

/// <summary>
/// Home controller for basic application routes
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IMediator mediator, ILogger<HomeController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get application status
    /// </summary>
    /// <returns>Application status information</returns>
    [HttpGet]
    [Route("")]
    [Route("status")]
    public IActionResult GetStatus()
    {
        _logger.LogInformation("Status endpoint accessed");

        return Ok(new
        {
            status = "running",
            message = "CycleStore API is running",
            version = "1.0.0",
            timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    /// <returns>Health status</returns>
    [HttpGet("health")]
    public IActionResult HealthCheck()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow
        });
    }
}
