using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;

    public AuthController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Hardcoded check for lab purposes — replace with real user lookup as needed
        if (request.Username == "admin" && request.Password == "admin123")
        {
            var token = _tokenService.GenerateToken(request.Username, "Admin");
            return Ok(new { Token = token });
        }

        if (request.Username == "user" && request.Password == "user123")
        {
            var token = _tokenService.GenerateToken(request.Username, "User");
            return Ok(new { Token = token });
        }

        return Unauthorized("Invalid credentials.");
    }
}

// public record LoginRequest(string Username, string Password);
public class LoginRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
}