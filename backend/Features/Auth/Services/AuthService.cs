using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.Data;
using TaskManagement.Features.Auth.DTOs;
using TaskManagement.Features.Auth.Entities;

namespace TaskManagement.Features.Auth.Services;

public class AuthService(
    AppDbContext db,
    IPasswordHasher<UserAccount> passwordHasher,
    JwtSettings jwtSettings)
{
    public async Task<bool> RegisterAsync(RegisterRequest input)
    {
        var email = input.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(user => user.Email == email))
        {
            return false;
        }

        var user = new UserAccount { Email = email };
        user.PasswordHash = passwordHasher.HashPassword(user, input.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return true;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest input)
    {
        var email = input.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(account => account.Email == email);
        if (user is null ||
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, input.Password) ==
            PasswordVerificationResult.Failed)
        {
            return null;
        }

        return CreateToken(user);
    }

    private AuthResponse CreateToken(UserAccount user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(10);
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(
            jwtSettings.Issuer,
            jwtSettings.Audience,
            claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expiresAt, user.Email);
    }
}
