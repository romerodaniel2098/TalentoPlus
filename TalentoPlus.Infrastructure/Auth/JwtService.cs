using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure.Auth;

public class JwtService : IJwtService
{
    public string CreateToken(Employee employee)
    {
        var key = Environment.GetEnvironmentVariable("JWT_KEY") ?? "dev_key_dev_key_dev_key_dev_key_123456";
        var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "TalentoPlus.Api";
        var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "TalentoPlus.Client";
        var expRaw = Environment.GetEnvironmentVariable("JWT_EXPIRES_MIN") ?? "60";
        var expMin = int.TryParse(expRaw, out var m) ? m : 60;

        var claims = new List<Claim>
        {
            new Claim("document", employee.Document),
            new Claim(ClaimTypes.Name, $"{employee.FirstName} {employee.LastName}"),
            new Claim(ClaimTypes.Email, employee.Email)
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddMinutes(expMin),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}