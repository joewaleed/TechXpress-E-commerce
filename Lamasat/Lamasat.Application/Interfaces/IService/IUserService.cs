using Lamasat.Application.DTOs.User;

namespace Lamasat.Application.Interfaces.IService
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<UserDto?> GetUserByEmailAsync(string email);
        Task<UserDto?> GetUserWithDetailsAsync(int userId);
        Task<UserDto?> GetUserWithOrdersAsync(int userId);
        Task<UserDto?> GetUserWithReviewsAsync(int userId);
        Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string role);
        Task<UserDto> RegisterUserAsync(RegisterDto registerDto);
        Task<UserDto?> UpdateUserProfileAsync(UpdateUserDto updateDto);
        Task<bool> DeleteUserAsync(int userId);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<bool> ActivateUserAsync(int userId);
        Task<bool> DeactivateUserAsync(int userId);
        Task<int> GetUserCountByRoleAsync(string role);
        Task<bool> EmailExistsAsync(string email);
        Task ToggleUserStatusAsync(int userId, bool isActive);
    }
}