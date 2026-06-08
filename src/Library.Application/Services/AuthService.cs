using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Library.Application.Interfaces;
using Library.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Library.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    // Register: hash password then persist user
    public async Task<string> RegisterAsync(string userName, string password, string role, CancellationToken cancellationToken = default)
    {
        var existing = await _userRepository.GetByUserNameAsync(userName, cancellationToken);
        if (existing != null) throw new InvalidOperationException("Username already taken.");

        var user = new User
        {
            UserName = userName,
            Role = role,
            PasswordHash = HashPassword(password)
        };

        await _userRepository.CreateAsync(user, cancellationToken);

        return GenerateToken(user);
    }

    // Login: verify password against stored hash
    public async Task<string> LoginAsync(string userName, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUserNameAsync(userName, cancellationToken);
        if (user == null) throw new InvalidOperationException("Invalid credentials.");

        if (string.IsNullOrEmpty(user.PasswordHash) || !VerifyPassword(user.PasswordHash, password))
            throw new InvalidOperationException("Invalid credentials.");

        return GenerateToken(user);
    }

    private string GenerateToken(User user)
    {
        var key = _configuration["JwtKey"] ?? "dev-secret-key-please-change";
        var issuer = _configuration["JwtIssuer"] ?? "library-api";
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role ?? "User")
        };

        var token = new JwtSecurityToken(issuer, issuer, claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // PBKDF2 helpers (simple, no external deps)
    private static string HashPassword(string password, int iterations = 100_000)
    {
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[16];
        rng.GetBytes(salt);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);

        // store as: iterations.saltBase64.hashBase64
        return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string stored, string password)
    {
        try
        {
            var parts = stored.Split('.', 3);
            if (parts.Length != 3) return false;
            var iterations = int.Parse(parts[0]);
            var salt = Convert.FromBase64String(parts[1]);
            var hash = Convert.FromBase64String(parts[2]);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            var computed = pbkdf2.GetBytes(hash.Length);
            return CryptographicOperations.FixedTimeEquals(computed, hash);
        }
        catch
        {
            return false;
        }
    }
}