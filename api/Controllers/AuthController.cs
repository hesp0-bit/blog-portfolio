using BlogApi.Dtos;
using BlogApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly TokenService _tokenService;

    public AuthController(IConfiguration configuration, 
        TokenService tokenService)
    {
        _configuration = configuration;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public ActionResult Login(LoginRequest request)
    {
        var username = _configuration.GetValue<string>("Admin:Username")
            ?? throw new InvalidOperationException("Falta username en la configuración.");

        if (!username.Equals(request.Username)) return Unauthorized();

        var passwordHasher = new PasswordHasher<object>();
        var passwordHash = _configuration.GetValue<string>("Admin:PasswordHash")
            ?? throw new InvalidOperationException("Falta password en la configuración.");

        if(passwordHasher.VerifyHashedPassword(new object(), passwordHash, request.Password)
             == PasswordVerificationResult.Failed) return Unauthorized();

        return Ok(new { token = _tokenService.CreateToken(username)});
    }
}