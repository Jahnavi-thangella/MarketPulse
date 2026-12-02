
using Microsoft.AspNetCore.Mvc;

namespace MarketPulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        var response = new
        {
            Application = "MarketPulse",
            Status = "Running",
            Version = "1.0.0"
        };

        return Ok(response);
    }
}
