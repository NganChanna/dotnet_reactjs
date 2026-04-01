using System;
using api.Dtos.Auth;
using api.Models;

namespace api.Services.Auth;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterUserAsync(RegisterDto register);
    Task<AuthResponseDto> LoginAsync(LoginDto login);
    Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
    string GenerateAccessToken(User user);
    Task<string> GenerateRefreshToken(User user);
}
