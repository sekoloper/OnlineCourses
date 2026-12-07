using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SubmissionService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PingController : ControllerBase
{
    [Authorize]
    [HttpGet]
    public IActionResult Get() => Ok(new { user = User.FindFirst("sub")?.Value, role = User.FindFirst("role")?.Value });
}