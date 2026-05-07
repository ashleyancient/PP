using LicenseVault.Data.Repositories;
using LicenseVault.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;

namespace LicenseVault.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly ISoftwareRepository _softwareRepo;
    private readonly IAlertRepository _alertRepo;

    private bool _isLoading = true;
    public bool IsLoading { get => _isLoading; set => SetField(ref _isLoading, value); }

    private int _totalSoftware;
    public int TotalSoftware { get => _totalSoftware; set => SetField(ref _totalSoftware, value); }

    private int _activeLicenses;
    public int ActiveLicenses { get => _activeLicenses; set => SetField(ref _activeLicenses, value); }

    private int _expiringSoon;
    public int ExpiringSoon { get => _expiringSoon; set => SetField(ref _expiringSoon, value); }

    private int _expired;
    public int Expired { get => _expired; set => SetField(ref _expired, value); }

    public ObservableCollection<Software> RecentSoftware { get; } = new();
    public ObservableCollection<LicenseAlert> UnreadAlerts { get; } = new();

    public ISeries[] CategoryChartSeries { get; private set; } = [];
    public ISeries[] InstallationsChartSeries { get; private set; } = [];
    public Axis[] InstallationsXAxes { get; private set; } = [];
    public Axis[] InstallationsYAxes { get; private set; } = [];

    private static readonly SKColor[] CategoryColors =
    [
        new(103, 80, 164),
        new(0, 188, 212),
        new(76, 175, 80),
        new(255, 152, 0),
        new(244, 67, 54),
        new(156, 39, 176)
    ];

    private static readonly Dictionary<SoftwareCategory, string> CategoryLabels = new()
    {
        { SoftwareCategory.OS,        "ОС" },
        { SoftwareCategory.Office,    "Офис" },
        { SoftwareCategory.Antivirus, "Антивирус" },
        { SoftwareCategory.Dev,       "Разработка" },
        { SoftwareCategory.Graphics,  "Графика" },
        { SoftwareCategory.Other,     "Прочее" }
    };

    public DashboardViewModel(ISoftwareRepository softwareRepo, IAlertRepository alertRepo)
    {
        _softwareRepo = softwareRepo;
        _alertRepo = alertRepo;
    }

    public async Task LoadAsync()
    {
        IsLoading = true;

        TotalSoftware = await _softwareRepo.GetTotalCountAsync();
        ActiveLicenses = await _softwareRepo.GetActiveCountAsync();
        ExpiringSoon = await _softwareRepo.GetExpiringSoonCountAsync();
        Expired = await _softwareRepo.GetExpiredCountAsync();

        var all = await _softwareRepo.GetAllAsync();

        RecentSoftware.Clear();
        foreach (var s in all.OrderByDescending(x => x.PurchaseDate).Take(8))
            RecentSoftware.Add(s);

        var alerts = await _alertRepo.GetAllAsync();
        UnreadAlerts.Clear();
        foreach (var a in alerts.Where(a => !a.IsRead).Take(10))
            UnreadAlerts.Add(a);

        BuildCategoryChart(all);
        BuildInstallationsChart(all);

        IsLoading = false;
    }

    private void BuildCategoryChart(List<Software> all)
    {
        var grouped = all.GroupBy(s => s.Category)
                         .Select(g => new { Category = g.Key, Count = g.Count() })
                         .OrderByDescending(x => x.Count)
                         .ToList();

        int colorIdx = 0;
        CategoryChartSeries = grouped.Select(g => (ISeries)new PieSeries<int>
        {
            Values = [g.Count],
            Name = CategoryLabels.GetValueOrDefault(g.Category, g.Category.ToString()),
            Fill = new SolidColorPaint(CategoryColors[colorIdx++ % CategoryColors.Length]),
            DataLabelsSize = 12,
            DataLabelsPaint = new SolidColorPaint(SKColors.White),
        }).ToArray();

        OnPropertyChanged(nameof(CategoryChartSeries));
    }

    private void BuildInstallationsChart(List<Software> all)
    {
        var top10 = all.OrderByDescending(s => s.UsedSeats).Take(10).ToList();

        InstallationsChartSeries =
        [
            new ColumnSeries<int>
            {
                Values = top10.Select(s => s.UsedSeats).ToArray(),
                Name = "Установок",
                Fill = new SolidColorPaint(new SKColor(103, 80, 164)),
                MaxBarWidth = 40,
                Rx = 4, Ry = 4
            }
        ];

        InstallationsXAxes =
        [
            new Axis
            {
                Labels = top10.Select(s => s.Name.Length > 18 ? s.Name[..18] + "…" : s.Name).ToArray(),
                LabelsRotation = -25,
                TextSize = 11,
                LabelsPaint = new SolidColorPaint(new SKColor(200, 200, 200))
            }
        ];

        InstallationsYAxes =
        [
            new Axis
            {
                TextSize = 11,
                LabelsPaint = new SolidColorPaint(new SKColor(200, 200, 200))
            }
        ];

        OnPropertyChanged(nameof(InstallationsChartSeries));
        OnPropertyChanged(nameof(InstallationsXAxes));
        OnPropertyChanged(nameof(InstallationsYAxes));
    }
}
