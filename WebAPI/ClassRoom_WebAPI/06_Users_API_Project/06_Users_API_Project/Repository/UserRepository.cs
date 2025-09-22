using System.Collections.Generic;
using System.Threading.Tasks;
using _06_Users_API_Project.Interface;
using _06_Users_API_Project.Model;
using Microsoft.EntityFrameworkCore;
namespace _06_dbset_users_API_Project.Repository
{
    


public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.dbset_users.ToListAsync();
    }

    public async Task<User> GetUserByIdAsync(int userId)
    {
        return await _context.dbset_users.FindAsync(userId);
    }

    public async Task<User> GetUserByUsernameAsync(string username)
    {
        return await _context.dbset_users.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task AddUserAsync(User user)
    {
        await _context.dbset_users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateUserAsync(User user)
    {
        _context.dbset_users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int userId)
    {
        var user = await GetUserByIdAsync(userId);
        if (user != null)
        {
            _context.dbset_users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}

}

