using UserManagement.Domain.Entities;

namespace UserManagement.Infrastructure.Repositories.Users
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<User?> GetByIdAsync(int id);
        Task DeleteAsync(User user);
        Task SaveChangesAsync();
        Task<List<User>> GetAllActiveAsync();
    }
}
