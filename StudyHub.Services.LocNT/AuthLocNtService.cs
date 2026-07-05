using StudyHub.Entities.LocNT.Models;
using StudyHub.Repositories.LocNT.DBContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudyHub.Services.LocNT;

/// <summary>
/// Handles authentication business logic: Register and Login.
/// Logout remains in the controller (token blacklist is an infrastructure concern).
/// </summary>
public class AuthLocNtService : IAuthLocNtService
{
    private readonly StudyHubContext _context;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<AspNetUserLocNt> _hasher = new();

    public AuthLocNtService(StudyHubContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // ─── Register ────────────────────────────────────────────────────────────

    public Task<string?> RegisterAsync(RegisterLocNtRequest request)
    {
        if (_context.AspNetUsers.Any(u => u.UserName == request.UserName))
            return Task.FromResult<string?>("Username already exists.");

        if (_context.AspNetUsers.Any(u => u.Email == request.Email))
            return Task.FromResult<string?>("Email already exists.");

        var newUser = new AspNetUserLocNt
        {
            Id                = Guid.NewGuid().ToString(),
            UserName          = request.UserName,
            NormalizedUserName = request.UserName.ToUpperInvariant(),
            Email             = request.Email,
            NormalizedEmail   = request.Email.ToUpperInvariant(),
            FullName          = request.FullName ?? string.Empty,
            EmailConfirmed    = false,
            IsActive          = true,
            CreatedAt         = DateTime.UtcNow,
            SecurityStamp     = Guid.NewGuid().ToString(),
            ConcurrencyStamp  = Guid.NewGuid().ToString()
        };

        // Hash using ASP.NET Identity PBKDF2 — same format as seed data
        newUser.PasswordHash = _hasher.HashPassword(newUser, request.Password);

        _context.AspNetUsers.Add(newUser);
        _context.SaveChanges();

        return Task.FromResult<string?>(null); // null = success
    }

    // ─── Login ───────────────────────────────────────────────────────────────

    public Task<string?> LoginAsync(LoginLocNtRequest request)
    {
        var user = _context.AspNetUsers
            .FirstOrDefault(u => u.Email == request.Email && u.IsActive);

        if (user == null)
            return Task.FromResult<string?>(null);

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash!, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return Task.FromResult<string?>(null);

        var token = GenerateJwtToken(user);
        return Task.FromResult<string?>(token);
    }

    // ─── Private helpers ──────────────────────────────────────────────────────

    private string GenerateJwtToken(AspNetUserLocNt user)
    {
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // Resolve role from AspNetUserRoles → AspNetRoles
        var roleName = (
            from ur in _context.AspNetUserRoles
            join r  in _context.AspNetRoles on ur.RoleId equals r.Id
            where ur.UserId == user.Id
            select r.Name
        ).FirstOrDefault() ?? string.Empty;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Jti,  Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier,     user.Id),
            new Claim(ClaimTypes.Name,               user.UserName ?? string.Empty),
            new Claim(ClaimTypes.Email,              user.Email    ?? string.Empty),
            new Claim(ClaimTypes.Role,               roleName),
        };

        var token = new JwtSecurityToken(
            issuer:             _config["Jwt:Issuer"],
            audience:           _config["Jwt:Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddMinutes(120),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
