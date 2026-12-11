using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using DTO.Response;
using Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Services.Interfaces;

namespace Services;

public class TokenService(IConfiguration config) : ITokenService
{
    private readonly IConfiguration _config = config;

    public string GenerateToken(UserForTokenGenerationResponse user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
        };

        ClaimRoles(user, claims);

        var jwtKey = _config["Jwt:Key"]!;

        if(jwtKey is null)
        {
            throw new InvalidTokenConfigException("null jwt key");
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
                _config["Jwt:Issuer"],
                _config["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddMonths(3),
                signingCredentials: credentials);

        var tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.WriteToken(token);
    }

    private void ClaimRoles(UserForTokenGenerationResponse user, List<Claim> claims)
    {
        if(user.IsVisitor)
        {
            claims.Add(new Claim(ClaimTypes.Role, "Visitor"));
        }

        if(user.IsOperator)
        {
            claims.Add(new Claim(ClaimTypes.Role, "Operator"));
        }

        if(user.IsAdmin)
        {
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));
        }
    }
}
