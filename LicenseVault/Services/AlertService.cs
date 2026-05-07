using LicenseVault.Data.Repositories;
using LicenseVault.Models;

namespace LicenseVault.Services;

public class AlertService
{
    private readonly ISoftwareRepository _softwareRepo;
    private readonly IAlertRepository _alertRepo;
    private readonly IInstallationRepository _installRepo;

    public AlertService(
        ISoftwareRepository softwareRepo,
        IAlertRepository alertRepo,
        IInstallationRepository installRepo)
    {
        _softwareRepo = softwareRepo;
        _alertRepo = alertRepo;
        _installRepo = installRepo;
    }

    public async Task<int> RunChecksAsync()
    {
        var softwares = await _softwareRepo.GetAllAsync();
        int created = 0;

        foreach (var sw in softwares)
        {
            if (sw.ExpiryDate.HasValue)
            {
                var days = (sw.ExpiryDate.Value.Date - DateTime.Today).TotalDays;

                if (days < 0)
                {
                    if (!await _alertRepo.ExistsAsync(sw.Id, AlertType.Expired))
                    {
                        await _alertRepo.AddAsync(new LicenseAlert
                        {
                            SoftwareId = sw.Id,
                            AlertType = AlertType.Expired,
                            Message = $"Лицензия на «{sw.Name}» истекла {Math.Abs((int)days)} дн. назад ({sw.ExpiryDate.Value:dd.MM.yyyy}).",
                            CreatedAt = DateTime.Now
                        });
                        created++;
                    }
                }
                else if (days <= 30)
                {
                    if (!await _alertRepo.ExistsAsync(sw.Id, AlertType.Expiring))
                    {
                        await _alertRepo.AddAsync(new LicenseAlert
                        {
                            SoftwareId = sw.Id,
                            AlertType = AlertType.Expiring,
                            Message = $"Лицензия на «{sw.Name}» истекает через {(int)days} дн. ({sw.ExpiryDate.Value:dd.MM.yyyy}). Требуется продление.",
                            CreatedAt = DateTime.Now
                        });
                        created++;
                    }
                }
            }

            var installs = await _installRepo.GetBySoftwareIdAsync(sw.Id);
            if (installs.Count > sw.TotalSeats && sw.LicenseType != LicenseType.Freeware)
            {
                if (!await _alertRepo.ExistsAsync(sw.Id, AlertType.OverLimit))
                {
                    await _alertRepo.AddAsync(new LicenseAlert
                    {
                        SoftwareId = sw.Id,
                        AlertType = AlertType.OverLimit,
                        Message = $"«{sw.Name}»: установлено {installs.Count} копий при лицензии на {sw.TotalSeats}. Превышение на {installs.Count - sw.TotalSeats} мест.",
                        CreatedAt = DateTime.Now
                    });
                    created++;
                }
            }
        }

        return created;
    }
}
