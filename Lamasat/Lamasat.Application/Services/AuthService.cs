using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using AutoMapper;
using Lamasat.Application.DTOs.Auth;
using Lamasat.Application.DTOs.User;
using Lamasat.Application.Interfaces;
using Lamasat.Application.Interfaces.IService;
using Lamasat.Application.Interfaces.Services;
using Lamasat.Domain;

namespace Lamasat.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private static readonly Dictionary<int, string> _refreshTokens = new();

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService,
            IMapper mapper,
            IUserService userService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _mapper = mapper;
            _userService = userService;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetUserByEmailAsync(loginDto.Email);
            if (user == null)
                throw new Exception("Invalid email or password");

            // Verify password (using SHA256 hash)
            if (!VerifyPassword(loginDto.Password, user.Password))
                throw new Exception("Invalid email or password");

            if (!user.IsActive)
                throw new Exception("Account is deactivated");

            // Generate tokens
            var token = _jwtService.GenerateToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Store refresh token
            _refreshTokens[user.UserId] = refreshToken;

            return new LoginResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                User = _mapper.Map<UserDto>(user),
                ExpiresAt = DateTime.UtcNow.AddMinutes(60)
            };
        }

        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
            return await _userService.RegisterUserAsync(registerDto);
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var principal = _jwtService.GetPrincipalFromExpiredToken(request.Token);
            if (principal == null)
                throw new Exception("Invalid token");

            var userIdClaim = principal.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                throw new Exception("Invalid token");

            var userId = int.Parse(userIdClaim);
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            // Validate refresh token
            if (!_refreshTokens.TryGetValue(userId, out var storedRefreshToken) ||
                storedRefreshToken != request.RefreshToken)
                throw new Exception("Invalid refresh token");

            // Generate new tokens
            var newToken = _jwtService.GenerateToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            // Update refresh token
            _refreshTokens[userId] = newRefreshToken;

            return new LoginResponseDto
            {
                Token = newToken,
                RefreshToken = newRefreshToken,
                User = _mapper.Map<UserDto>(user),
                ExpiresAt = DateTime.UtcNow.AddMinutes(60)
            };
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            _refreshTokens.Remove(userId);
            return await Task.FromResult(true);
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            var principal = _jwtService.ValidateToken(token);
            return await Task.FromResult(principal != null);
        }

        public UserDto? GetCurrentUser()
        {
            // This will be implemented with HttpContext
            return null;
        }

        #region Helper Methods

        private bool VerifyPassword(string password, string hashedPassword)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            var computedHash = Convert.ToBase64String(hashedBytes);
            return computedHash == hashedPassword;
        }

        #endregion
    }
}