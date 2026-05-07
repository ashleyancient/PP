using LicenseVault.Models;
using Microsoft.EntityFrameworkCore;

namespace LicenseVault.Data.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<List<User>> GetAllAsync();
    Task<User> AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(int id);
}

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _ctx;

    public UserRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<User?> GetByUsernameAsync(string username) =>
        _ctx.Users.FirstOrDefaultAsync(u => u.Username == username);

    public Task<List<User>> GetAllAsync() =>
        _ctx.Users.OrderBy(u => u.FullName).ToListAsync();

    public async Task<User> AddAsync(User user)
    {
        _ctx.Users.Add(user);
        await _ctx.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        _ctx.Users.Update(user);
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var u = await _ctx.Users.FindAsync(id);
        if (u != null)
        {
            _ctx.Users.Remove(u);
            await _ctx.SaveChangesAsync();
        }
    }
}
