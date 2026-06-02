using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IConfiguration configuration;
    private readonly IWebHostEnvironment environment;

    public AuthController(IConfiguration configuration, IWebHostEnvironment environment)
    {
        this.configuration = configuration;
        this.environment = environment;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public ActionResult<DevLoginResponse> Login([FromBody] DevLoginRequest request)
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        var jwtSection = configuration.GetSection("Jwt");
        var configuredUsername = jwtSection["DevUsername"] ?? "dev";
        var configuredPassword = jwtSection["DevPassword"] ?? "dev123";

        if (!string.Equals(request.Username, configuredUsername, StringComparison.Ordinal) ||
            !string.Equals(request.Password, configuredPassword, StringComparison.Ordinal))
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer is not configured.");
        var audience = jwtSection["Audience"] ?? throw new InvalidOperationException("Jwt:Audience is not configured.");
        var key = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.");
        var expiresMinutes = int.TryParse(jwtSection["ExpiresMinutes"], out var parsedMinutes) ? parsedMinutes : 60;
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(expiresMinutes);

        var tokenDescriptor = new JwtSecurityToken(
            issuer,
            audience,
            claims: [
                new Claim(JwtRegisteredClaimNames.Sub, request.Username),
                new Claim(JwtRegisteredClaimNames.UniqueName, request.Username),
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, "Developer")
            ],
            expires: expiresAtUtc,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256));

        var accessToken = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

        return Ok(new DevLoginResponse(accessToken, "Bearer", expiresAtUtc));
    }

    public sealed record DevLoginRequest(string Username, string Password);

    public sealed record DevLoginResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc);
}