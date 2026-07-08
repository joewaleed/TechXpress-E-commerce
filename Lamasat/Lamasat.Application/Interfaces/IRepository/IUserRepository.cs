using Lamasat.Domain;

namespace Lamasat.Application.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserWithDetailsAsync(int userId);
        Task<IEnumerable<User>> GetUsersByRoleAsync(string role);
        Task<User?> GetUserWithOrdersAsync(int userId);
        Task<User?> GetUserWithReviewsAsync(int userId);
        Task<bool> UpdateUserProfileAsync(User user);
        Task<bool> EmailExistsAsync(string email);
        Task<IEnumerable<User>> GetActiveUsersAsync();
        Task<int> GetUserCountByRoleAsync(string role);
    }
}