using Microsoft.EntityFrameworkCore;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.Context;

namespace UserManagement.Infrastructure.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(User user) => await _context.Users.AddAsync(user);
        public async Task<User?> GetByIdAsync(int id) => await _context.Users.FindAsync(id);
        public async Task DeleteAsync(User user)
        {
            user.IsActive = false;
            _context.Users.Update(user);
            await Task.CompletedTask;
        }
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
        public async Task<List<User>> GetAllActiveAsync() => await _context.Users.Where(u => u.IsActive).ToListAsync();
    }
}
