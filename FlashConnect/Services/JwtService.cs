using FlashConnect.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace FlashConnect.Services;
public class JwtService: IJwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> GenerateTokenAsync(string userId, string username,string role)
    {
        var jwtConfig = _configuration.GetSection("Jwt");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtConfig["Key"]!)
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            //new Claim(ClaimTypes.NameIdentifier, userId),//添加userId,内置的
            new Claim("userId", userId),
        
            //new Claim(ClaimTypes.Name, username),//添加username，内置的
            new Claim("username", username),

            new Claim("role", role),//使用自定义role时取消注释
            //new Claim(ClaimTypes.Role, "Admin"),
            
            new Claim("custom", "customValue")
        };

        var token = new JwtSecurityToken(
            issuer: jwtConfig["Issuer"],
            audience: jwtConfig["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(jwtConfig["ExpireMinutes"])
            ),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}