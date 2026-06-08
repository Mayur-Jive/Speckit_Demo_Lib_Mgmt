using Microsoft.AspNetCore.Mvc;
using Library.Api.Dto;
using Library.Application.Services;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var token = await _authService.RegisterAsync(request.UserName, request.Password, request.Role, cancellationToken);
            return Ok(new AuthResponse(token));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Register failed for {UserName}", request.UserName);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var token = await _authService.LoginAsync(request.UserName, request.Password, cancellationToken);
            return Ok(new AuthResponse(token));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Login failed for {UserName}", request.UserName);
            return BadRequest(new { error = ex.Message });
        }
    }
}