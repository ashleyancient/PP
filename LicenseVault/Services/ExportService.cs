using LicenseVault.Models;
using System.IO;
using System.Text;

namespace LicenseVault.Services;

public class ExportService
{
    private static readonly Dictionary<SoftwareCategory, string> CategoryNames = new()
    {
        { SoftwareCategory.OS,       "ОС" },
        { SoftwareCategory.Office,   "Офис" },
        { SoftwareCategory.Antivirus,"Антивирус" },
        { SoftwareCategory.Dev,      "Разработка" },
        { SoftwareCategory.Graphics, "Графика" },
        { SoftwareCategory.Other,    "Прочее" }
    };

    private static readonly Dictionary<LicenseType, string> LicenseNames = new()
    {
        { LicenseType.Single,       "Единичная" },
        { LicenseType.Volume,       "Корпоративная" },
        { LicenseType.Subscription, "Подписка" },
        { LicenseType.OEM,          "OEM" },
        { LicenseType.Freeware,     "Бесплатная" }
    };

    public string ExportSoftwaresToCsv(IEnumerable<Software> softwares)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Название;Разработчик;Версия;Категория;Тип лицензии;Мест всего;Используется;Дата покупки;Дата истечения;Стоимость;Статус");

        foreach (var sw in softwares)
        {
            string status = sw.IsExpired ? "Просрочена" :
                            sw.IsExpiringSoon ? "Скоро истекает" : "Активна";
            sb.AppendLine(string.Join(";",
                Escape(sw.Name),
                Escape(sw.Developer),
                Escape(sw.Version),
                CategoryNames.GetValueOrDefault(sw.Category, sw.Category.ToString()),
                LicenseNames.GetValueOrDefault(sw.LicenseType, sw.LicenseType.ToString()),
                sw.TotalSeats,
                sw.UsedSeats,
                sw.PurchaseDate.ToString("dd.MM.yyyy"),
                sw.ExpiryDate?.ToString("dd.MM.yyyy") ?? "Бессрочно",
                sw.Cost.ToString("N2"),
                status
            ));
        }

        return sb.ToString();
    }

    public async Task SaveToFileAsync(string content, string filePath)
    {
        await File.WriteAllTextAsync(filePath, content, Encoding.UTF8);
    }

    private static string Escape(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
