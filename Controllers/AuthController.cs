using Microsoft.AspNetCore.Mvc;
using VladenAuth.Models;
using VladenAuth.Services;

namespace VladenAuth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IEmailService _emailService;

    public AuthController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    // Example: send a verification email after registration
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        // TODO: create user, generate token, etc.

        await _emailService.SendAsync(new EmailRequest
        {
            To = request.Email,
            ToName = request.Name,
            Subject = "Verify your email",
            Body = $"""
                <h1>Welcome, {request.Name}!</h1>
                <p>Click the link below to verify your email address.</p>
                <a href="https://yourapp.com/verify?token=GENERATED_TOKEN">Verify Email</a>
                """,
            IsHtml = true
        }, cancellationToken);

        return Ok(new { message = "Registration successful. Please check your email." });
    }
}

public record RegisterRequest(string Email, string Name, string Password);
