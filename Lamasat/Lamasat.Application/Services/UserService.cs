using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Lamasat.Application.DTOs.User;
using Lamasat.Application.Interfaces;
using Lamasat.Application.Interfaces.IService;
using Lamasat.Application.Interfaces.Services;
using Lamasat.Domain;

namespace Lamasat.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto?> GetUserWithDetailsAsync(int userId)
        {
            var user = await _userRepository.GetUserWithDetailsAsync(userId);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto?> GetUserWithOrdersAsync(int userId)
        {
            var user = await _userRepository.GetUserWithOrdersAsync(userId);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task ToggleUserStatusAsync(int userId, bool isActive) {
            // 1. Fetch the user from your repository
            var user = await _userRepository.GetByIdAsync(userId);

            if (user != null) {
                // 2. Update the status
                user.IsActive = isActive;

                // 3. Save the changes
                await _userRepository.UpdateUserProfileAsync(user);
            }
        }

        public async Task<UserDto?> GetUserWithReviewsAsync(int userId)
        {
            var user = await _userRepository.GetUserWithReviewsAsync(userId);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string role)
        {
            var users = await _userRepository.GetUsersByRoleAsync(role);
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto> RegisterUserAsync(RegisterDto registerDto) {
            if (await _userRepository.EmailExistsAsync(registerDto.Email))
                throw new Exception("Email already registered");

            var user = _mapper.Map<User>(registerDto);
            user.Password = HashPassword(registerDto.Password);
            user.IsActive = true;
            user.CreatedAt = DateTime.UtcNow;
            user.Role = registerDto.Role;

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto?> UpdateUserProfileAsync(UpdateUserDto updateDto)
        {
            var user = await _userRepository.GetByIdAsync(updateDto.UserId);
            if (user == null)
                return null;

            _mapper.Map(updateDto, user);
            await _userRepository.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;

            user.IsActive = false;
            await _userRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;

            if (!VerifyPassword(currentPassword, user.Password))
                return false;

            user.Password = HashPassword(newPassword);
            await _userRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActivateUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;

            user.IsActive = true;
            await _userRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;

            user.IsActive = false;
            await _userRepository.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetUserCountByRoleAsync(string role)
        {
            return await _userRepository.GetUserCountByRoleAsync(role);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _userRepository.EmailExistsAsync(email);
        }

        #region Password Hashing Methods

        /// <summary>
        /// Hashes a password using SHA256
        /// </summary>
        /// <param name="password">Plain text password</param>
        /// <returns>Hashed password as Base64 string</returns>
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        /// <summary>
        /// Verifies a password against a hash
        /// </summary>
        /// <param name="password">Plain text password to verify</param>
        /// <param name="hashedPassword">Stored hashed password</param>
        /// <returns>True if password matches</returns>
        private bool VerifyPassword(string password, string hashedPassword)
        {
            return HashPassword(password) == hashedPassword;
        }

        #endregion
    }
}