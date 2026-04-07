using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SecureController : ControllerBase
{
    [HttpGet]
    public IActionResult GetSecret()
    {
        var username = User.Identity?.Name ?? "Unknown";
        return Ok($"Hello, {username}! You have access to this protected endpoint.");
    }
}
