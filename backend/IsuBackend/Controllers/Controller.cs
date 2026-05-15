using IsuBackend.DTOs;
using IsuBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace IsuBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase // Changed from "Controller" to "AiController"
{
    private readonly AiService _Service;

    public AiController(AiService Service)
    {
        _Service = Service;
    }

    [HttpPost("summary")]
    public async Task<IActionResult> GetSummary([FromBody] UserStatsResponse stats)
    {
        var summary = await _Service.GenerateManagementSummaryAsync(stats.RecentRecords);
        return Ok(new EvaluationSummaryResponse { Summary = summary });
    }
}