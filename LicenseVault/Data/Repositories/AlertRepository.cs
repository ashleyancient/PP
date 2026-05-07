using LicenseVault.Models;
using Microsoft.EntityFrameworkCore;

namespace LicenseVault.Data.Repositories;

public interface IAlertRepository
{
    Task<List<LicenseAlert>> GetAllAsync();
    Task<int> GetUnreadCountAsync();
    Task AddAsync(LicenseAlert alert);
    Task MarkAsReadAsync(int id);
    Task MarkAllAsReadAsync();
    Task<bool> ExistsAsync(int softwareId, AlertType type);
}

public class AlertRepository : IAlertRepository
{
    private readonly AppDbContext _ctx;

    public AlertRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<LicenseAlert>> GetAllAsync() =>
        await _ctx.Alerts
            .Include(a => a.Software)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

    public Task<int> GetUnreadCountAsync() =>
        _ctx.Alerts.CountAsync(a => !a.IsRead);

    public async Task AddAsync(LicenseAlert alert)
    {
        _ctx.Alerts.Add(alert);
        await _ctx.SaveChangesAsync();
    }

    public async Task MarkAsReadAsync(int id)
    {
        var alert = await _ctx.Alerts.FindAsync(id);
        if (alert != null)
        {
            alert.IsRead = true;
            await _ctx.SaveChangesAsync();
        }
    }

    public async Task MarkAllAsReadAsync()
    {
        await _ctx.Alerts.Where(a => !a.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsRead, true));
    }

    public Task<bool> ExistsAsync(int softwareId, AlertType type) =>
        _ctx.Alerts.AnyAsync(a => a.SoftwareId == softwareId && a.AlertType == type && !a.IsRead);
}
