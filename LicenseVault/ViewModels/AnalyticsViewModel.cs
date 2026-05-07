using LicenseVault.Data.Repositories;
using LicenseVault.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;

namespace LicenseVault.ViewModels;

public class TopSoftwareItem
{
    public string Name { get; set; } = string.Empty;
    public int Installations { get; set; }
    public int MaxInstallations { get; set; }
    public double Percentage => MaxInstallations > 0 ? (double)Installations / MaxInstallations * 100 : 0;
}

public class ExpiringItem
{
    public string Name { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public int DaysLeft { get; set; }
    public bool IsExpired => DaysLeft < 0;
}

public class AnalyticsViewModel : BaseViewModel
{
    private readonly ISoftwareRepository _softwareRepo;

    private bool _isLoading = true;
    public bool IsLoading { get => _isLoading; set => SetField(ref _isLoading, value); }

    private decimal _totalCost;
    public decimal TotalCost { get => _totalCost; set => SetField(ref _totalCost, value); }

    public ObservableCollection<TopSoftwareItem> TopSoftwares { get; } = new();
    public ObservableCollection<ExpiringItem> ExpiringThisMonth { get; } = new();

    public ISeries[] LicenseTypeChartSeries { get; private set; } = [];
    public ISeries[] RoomChartSeries { get; private set; } = [];
    public ISeries[] CostChartSeries { get; private set; } = [];
    public Axis[] RoomXAxes { get; private set; } = [];
    public Axis[] RoomYAxes { get; private set; } = [];
    public Axis[] CostXAxes { get; private set; } = [];
    public Axis[] CostYAxes { get; private set; } = [];

    private static readonly SKColor[] PieColors =
    [
        new(103, 80, 164), new(0, 188, 212), new(76, 175, 80),
        new(255, 152, 0), new(244, 67, 54)
    ];

    private static readonly Dictionary<LicenseType, string> LicenseTypeNames = new()
    {
        { LicenseType.Single,       "Единичная" },
        { LicenseType.Volume,       "Корпоративная" },
        { LicenseType.Subscription, "Подписка" },
        { LicenseType.OEM,          "OEM" },
        { LicenseType.Freeware,     "Бесплатная" }
    };

    public AnalyticsViewModel(ISoftwareRepository softwareRepo)
    {
        _softwareRepo = softwareRepo;
    }

    public async Task LoadAsync()
    {
        IsLoading = true;

        var all = await _softwareRepo.GetAllAsync();

        TotalCost = all.Sum(s => s.Cost);

        BuildTopSoftwares(all);
        BuildExpiringThisMonth(all);
        BuildLicenseTypeChart(all);
        BuildRoomChart(all);
        BuildCostChart(all);

        IsLoading = false;
    }

    private void BuildTopSoftwares(List<Software> all)
    {
        var top = all.OrderByDescending(s => s.UsedSeats).Take(5).ToList();
        int max = top.FirstOrDefault()?.UsedSeats ?? 1;

        TopSoftwares.Clear();
        foreach (var s in top)
            TopSoftwares.Add(new TopSoftwareItem
            {
                Name = s.Name,
                Installations = s.UsedSeats,
                MaxInstallations = max
            });
    }

    private void BuildExpiringThisMonth(List<Software> all)
    {
        var endOfMonth = DateTime.Today.AddDays(31);
        ExpiringThisMonth.Clear();

        foreach (var s in all.Where(s => s.ExpiryDate.HasValue &&
                                          s.ExpiryDate.Value <= endOfMonth)
                              .OrderBy(s => s.ExpiryDate))
        {
            ExpiringThisMonth.Add(new ExpiringItem
            {
                Name = s.Name,
                ExpiryDate = s.ExpiryDate!.Value,
                DaysLeft = s.DaysUntilExpiry ?? 0
            });
        }
    }

    private void BuildLicenseTypeChart(List<Software> all)
    {
        var groups = all.GroupBy(s => s.LicenseType)
                        .Select(g => new { Type = g.Key, Count = g.Count() })
                        .OrderByDescending(x => x.Count)
                        .ToList();

        int ci = 0;
        LicenseTypeChartSeries = groups.Select(g => (ISeries)new PieSeries<int>
        {
            Values = [g.Count],
            Name = LicenseTypeNames.GetValueOrDefault(g.Type, g.Type.ToString()),
            Fill = new SolidColorPaint(PieColors[ci++ % PieColors.Length]),
            DataLabelsSize = 12,
            DataLabelsPaint = new SolidColorPaint(SKColors.White)
        }).ToArray();

        OnPropertyChanged(nameof(LicenseTypeChartSeries));
    }

    private void BuildRoomChart(List<Software> all)
    {
        var installs = all.SelectMany(s => s.Installations).ToList();
        var roomGroups = installs.GroupBy(i => i.Room)
                                  .Select(g => new { Room = g.Key, Count = g.Count() })
                                  .OrderByDescending(x => x.Count)
                                  .Take(8)
                                  .ToList();

        RoomChartSeries =
        [
            new ColumnSeries<int>
            {
                Values = roomGroups.Select(g => g.Count).ToArray(),
                Name = "Установок",
                Fill = new SolidColorPaint(new SKColor(0, 188, 212)),
                MaxBarWidth = 40,
                Rx = 4, Ry = 4
            }
        ];

        RoomXAxes =
        [
            new Axis
            {
                Labels = roomGroups.Select(g => g.Room.Length > 15 ? g.Room[..15] + "…" : g.Room).ToArray(),
                LabelsRotation = -20,
                TextSize = 10,
                LabelsPaint = new SolidColorPaint(new SKColor(200, 200, 200))
            }
        ];

        RoomYAxes =
        [
            new Axis
            {
                TextSize = 11,
                LabelsPaint = new SolidColorPaint(new SKColor(200, 200, 200))
            }
        ];

        OnPropertyChanged(nameof(RoomChartSeries));
        OnPropertyChanged(nameof(RoomXAxes));
        OnPropertyChanged(nameof(RoomYAxes));
    }

    private void BuildCostChart(List<Software> all)
    {
        var byYear = all.Where(s => s.Cost > 0)
                        .GroupBy(s => s.PurchaseDate.Year)
                        .Select(g => new { Year = g.Key, Total = g.Sum(s => s.Cost) })
                        .OrderBy(x => x.Year)
                        .ToList();

        CostChartSeries =
        [
            new LineSeries<decimal>
            {
                Values = byYear.Select(g => g.Total).ToArray(),
                Name = "Расходы (₽)",
                Stroke = new SolidColorPaint(new SKColor(103, 80, 164), 3),
                Fill = new SolidColorPaint(new SKColor(103, 80, 164, 40)),
                GeometrySize = 8,
                GeometryFill = new SolidColorPaint(new SKColor(103, 80, 164)),
                GeometryStroke = new SolidColorPaint(SKColors.White, 2)
            }
        ];

        CostXAxes =
        [
            new Axis
            {
                Labels = byYear.Select(g => g.Year.ToString()).ToArray(),
                TextSize = 11,
                LabelsPaint = new SolidColorPaint(new SKColor(200, 200, 200))
            }
        ];

        CostYAxes =
        [
            new Axis
            {
                TextSize = 11,
                LabelsPaint = new SolidColorPaint(new SKColor(200, 200, 200)),
                Labeler = v => $"{v / 1000:N0}к ₽"
            }
        ];

        OnPropertyChanged(nameof(CostChartSeries));
        OnPropertyChanged(nameof(CostXAxes));
        OnPropertyChanged(nameof(CostYAxes));
    }
}
