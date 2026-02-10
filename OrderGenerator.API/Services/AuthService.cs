using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using OrderGenerator.API.Models;

namespace OrderGenerator.API.Services;

public class AuthService
{
    private readonly IConfiguration _configuration;
    private readonly Dictionary<string, User> _users;

    public AuthService(IConfiguration configuration)
    {
        _configuration = configuration;
        
        // Usuários de exemplo (em produção, use um banco de dados)
        _users = new Dictionary<string, User>
        {
            { "admin", new User { Id = 1, Username = "admin", PasswordHash = HashPassword("admin123"), Role = "Admin" } },
            { "trader", new User { Id = 2, Username = "trader", PasswordHash = HashPassword("trader123"), Role = "User" } }
        };
    }

    public (bool success, string token, string username) Authenticate(string username, string password)
    {
        if (!_users.TryGetValue(username, out var user))
            return (false, string.Empty, string.Empty);

        if (user.PasswordHash != HashPassword(password))
            return (false, string.Empty, string.Empty);

        var token = GenerateJwtToken(user);
        return (true, token, user.Username);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? "your-super-secret-key-min-32-chars-long";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"] ?? "OrderGeneratorAPI",
            audience: jwtSettings["Audience"] ?? "OrderGeneratorClient",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
