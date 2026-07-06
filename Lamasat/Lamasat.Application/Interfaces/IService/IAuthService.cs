using Lamasat.Application.DTOs.Auth;
using Lamasat.Application.DTOs.User;

namespace Lamasat.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
        Task<UserDto> RegisterAsync(RegisterDto registerDto);
        Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task<bool> LogoutAsync(int userId);
        Task<bool> ValidateTokenAsync(string token);
        UserDto? GetCurrentUser();
    }
}