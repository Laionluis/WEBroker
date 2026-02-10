using Microsoft.AspNetCore.Mvc;
using OrderGenerator.API.Models;
using OrderGenerator.API.Services;

namespace OrderGenerator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new LoginResponse 
            { 
                Success = false, 
                Message = "Username and password are required" 
            });
        }

        var (success, token, username) = _authService.Authenticate(request.Username, request.Password);

        if (!success)
        {
            return Unauthorized(new LoginResponse 
            { 
                Success = false, 
                Message = "Invalid username or password" 
            });
        }

        return Ok(new LoginResponse
        {
            Success = true,
            Message = "Login successful",
            Token = token,
            Username = username
        });
    }

    [HttpGet("validate")]
    public IActionResult ValidateToken()
    {
        return Ok(new { valid = true, username = User.Identity?.Name });
    }
}
