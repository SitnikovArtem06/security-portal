using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SecurityPortal.Domain;
using Microsoft.IdentityModel.Tokens;

namespace SecurityPortal.Api.Auth;

public class DevTokenIssuer(string issuer, string audience, string signingKey)
{
    public string Issue(User user)
    {
        var claims = new[]
        {
            new Claim("sub", user.ExternalSubject),
            new Claim("name", user.FullName),
            new Claim("email", user.Email),
            new Claim("role", user.Role.ToString())
        };
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)), SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
