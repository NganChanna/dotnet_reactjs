using System;
using System.Security.Claims;
using System.Text;
using api.Data;
using api.Dtos.Auth;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace api.Services.Auth;

public class AuthService(AppDbContext dbContext, IConfiguration _configuration) : IAuthService
{
    public async Task<AuthResponseDto> LoginAsync(LoginDto login)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == login.Email) ?? throw new UnauthorizedAccessException("Invalid email or Password.");

        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);

        if (result == PasswordVerificationResult.Failed) throw new UnauthorizedAccessException("Invalid email or Password.");
        return new AuthResponseDto
        {
            AccessToken = GenerateAccessToken(user),
            RefreshToken = await GenerateRefreshToken(user),
            User = new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                ImageUrl = user.ImageUrl,
                Role = user.Role.ToString(),
                CreatedAt = user.CreatedAt,
            }
        };
    }

    public async Task<AuthResponseDto> RegisterUserAsync(RegisterDto register)
    {
        var hashedPassword = new PasswordHasher<User>().HashPassword(null!, register.Password);
        var newUser = new User
        {
            Email = register.Email,
            PasswordHash = hashedPassword,
            FirstName = register.FirstName,
            LastName = register.LastName,
        };
        dbContext.Add(newUser);
        await dbContext.SaveChangesAsync();

        var refreshToken = await GenerateRefreshToken(newUser);
        return new AuthResponseDto
        {
            AccessToken = GenerateAccessToken(newUser),
            RefreshToken = refreshToken,
            User = new UserDto
            {
                Id = newUser.Id,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                PasswordHash = hashedPassword,
                Email = newUser.Email,
                Role = newUser.Role.ToString(),
                CreatedAt = newUser.CreatedAt,
            }
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
    {
        var storedToken = await dbContext.RefreshTokens.Include(rt => rt.User)
        .FirstOrDefaultAsync(rt => rt.Token == refreshToken) ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        if (storedToken.ExpiresAt <= DateTime.UtcNow || storedToken.RevokedAt is not null) throw new UnauthorizedAccessException("Refresh token is expired or revoked.");

        var user = storedToken.User;
        var newRefreshToken = await GenerateRefreshToken(user);

        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.ReplacedByToken = newRefreshToken;

        await dbContext.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = GenerateAccessToken(user),
            RefreshToken = newRefreshToken,
            User = new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                ImageUrl = user.ImageUrl,
                Role = user.Role.ToString(),
                CreatedAt = user.CreatedAt
            }
        };
    }

    public string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


    public async Task<string> GenerateRefreshToken(User user)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        dbContext.RefreshTokens.Add(refreshToken);
        await dbContext.SaveChangesAsync();

        return token;
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var storedToken = await dbContext.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken) ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        if (storedToken.RevokedAt is not null) return;

        storedToken.RevokedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync();
    }
}
