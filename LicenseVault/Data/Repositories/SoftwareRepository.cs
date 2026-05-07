using LicenseVault.Models;
using Microsoft.EntityFrameworkCore;

namespace LicenseVault.Data.Repositories;

public interface ISoftwareRepository
{
    Task<List<Software>> GetAllAsync();
    Task<Software?> GetByIdAsync(int id);
    Task<Software> AddAsync(Software software);
    Task UpdateAsync(Software software);
    Task DeleteAsync(int id);
    Task<int> GetTotalCountAsync();
    Task<int> GetActiveCountAsync();
    Task<int> GetExpiringSoonCountAsync();
    Task<int> GetExpiredCountAsync();
}

public class SoftwareRepository : ISoftwareRepository
{
    private readonly AppDbContext _ctx;

    public SoftwareRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<Software>> GetAllAsync() =>
        await _ctx.Softwares
            .Include(s => s.Installations.Where(i => i.IsActive))
            .OrderBy(s => s.Name)
            .ToListAsync();

    public async Task<Software?> GetByIdAsync(int id) =>
        await _ctx.Softwares
            .Include(s => s.Installations)
            .Include(s => s.Alerts)
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Software> AddAsync(Software software)
    {
        _ctx.Softwares.Add(software);
        await _ctx.SaveChangesAsync();
        return software;
    }

    public async Task UpdateAsync(Software software)
    {
        _ctx.Softwares.Update(software);
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var sw = await _ctx.Softwares.FindAsync(id);
        if (sw != null)
        {
            _ctx.Softwares.Remove(sw);
            await _ctx.SaveChangesAsync();
        }
    }

    public Task<int> GetTotalCountAsync() => _ctx.Softwares.CountAsync();

    public Task<int> GetActiveCountAsync() =>
        _ctx.Softwares.CountAsync(s => s.ExpiryDate == null || s.ExpiryDate.Value >= DateTime.Today);

    public Task<int> GetExpiringSoonCountAsync() =>
        _ctx.Softwares.CountAsync(s =>
            s.ExpiryDate.HasValue &&
            s.ExpiryDate.Value >= DateTime.Today &&
            s.ExpiryDate.Value <= DateTime.Today.AddDays(30));

    public Task<int> GetExpiredCountAsync() =>
        _ctx.Softwares.CountAsync(s => s.ExpiryDate.HasValue && s.ExpiryDate.Value < DateTime.Today);
}
