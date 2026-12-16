using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace PraxisFlow.Api.Controllers;
[ApiController, Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth"), Route("api/auth")]
public sealed class AuthController(IConfiguration config) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    { var valid = request.Email.Equals("admin@praxisflow.local", StringComparison.OrdinalIgnoreCase) && request.Password == "PraxisFlow-Demo-2026!"; if (!valid) return Unauthorized(new { message = "Ungültige Zugangsdaten." }); var claims = new[] { new Claim(ClaimTypes.Name, request.Email), new Claim(ClaimTypes.Role, "Admin") }; var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Auth:SigningKey"] ?? "PraxisFlow-local-demo-signing-key-change-me-2026")); var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)); return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), user = new { name = "PraxisFlow Admin", role = "Admin" } }); }
}
public sealed record LoginRequest(string Email, string Password);
