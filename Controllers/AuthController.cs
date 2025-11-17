using LibraryManagementApi.DTOs.Auth;
using LibraryManagementApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var member = await _auth.RegisterAsync(dto);
        if (member == null)
            return BadRequest("Email already exists");

        return Ok("Registered successfully");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var response = await _auth.LoginAsync(dto);
        if (response == null)
            return Unauthorized("Invalid credentials");

        return Ok(response);
    }
}
