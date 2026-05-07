using LicenseVault.Models;
using Microsoft.EntityFrameworkCore;

namespace LicenseVault.Data.Repositories;

public interface IInstallationRepository
{
    Task<List<Installation>> GetAllAsync();
    Task<List<Installation>> GetBySoftwareIdAsync(int softwareId);
    Task<Installation> AddAsync(Installation installation);
    Task DeleteAsync(int id);
}

public class InstallationRepository : IInstallationRepository
{
    private readonly AppDbContext _ctx;

    public InstallationRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<Installation>> GetAllAsync() =>
        await _ctx.Installations
            .Include(i => i.Software)
            .OrderBy(i => i.Software.Name)
            .ThenBy(i => i.Room)
            .ToListAsync();

    public async Task<List<Installation>> GetBySoftwareIdAsync(int softwareId) =>
        await _ctx.Installations
            .Where(i => i.SoftwareId == softwareId && i.IsActive)
            .OrderBy(i => i.Room)
            .ToListAsync();

    public async Task<Installation> AddAsync(Installation installation)
    {
        _ctx.Installations.Add(installation);
        await _ctx.SaveChangesAsync();
        return installation;
    }

    public async Task DeleteAsync(int id)
    {
        var inst = await _ctx.Installations.FindAsync(id);
        if (inst != null)
        {
            inst.IsActive = false;
            await _ctx.SaveChangesAsync();
        }
    }
}
