using BCrypt.Net;
using LicenseVault.Models;
using Microsoft.EntityFrameworkCore;

namespace LicenseVault.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Users.AnyAsync()) return;

        // --- Пользователи ---
        var users = new List<User>
        {
            new() { Username = "admin",  PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),  Role = UserRole.Admin,  FullName = "Иванов Алексей Николаевич" },
            new() { Username = "viewer", PasswordHash = BCrypt.Net.BCrypt.HashPassword("viewer123"), Role = UserRole.Viewer, FullName = "Петрова Мария Сергеевна" }
        };
        await context.Users.AddRangeAsync(users);

        // --- Программное обеспечение ---
        var today = DateTime.Today;
        var softwares = new List<Software>
        {
            new()
            {
                Name = "Windows 11 Pro", Developer = "Microsoft", Version = "23H2",
                Category = SoftwareCategory.OS, LicenseType = LicenseType.Volume,
                TotalSeats = 120, PurchaseDate = new DateTime(2023, 9, 1),
                ExpiryDate = null, Cost = 485000m,
                LicenseKey = "MNXKD-43622-PB38Q-MBP49-QP9T4",
                Notes = "Корпоративная лицензия на весь учебный корпус"
            },
            new()
            {
                Name = "Microsoft Office 365 EDU", Developer = "Microsoft", Version = "2024",
                Category = SoftwareCategory.Office, LicenseType = LicenseType.Subscription,
                TotalSeats = 200, PurchaseDate = new DateTime(2024, 1, 15),
                ExpiryDate = today.AddDays(18), Cost = 320000m,
                LicenseKey = "OFFICE-EDU-2024-XXXX-YYYY",
                Notes = "Подписка истекает, требует продления"
            },
            new()
            {
                Name = "Kaspersky Endpoint Security", Developer = "АО Лаборатория Касперского", Version = "12.3",
                Category = SoftwareCategory.Antivirus, LicenseType = LicenseType.Volume,
                TotalSeats = 150, PurchaseDate = new DateTime(2023, 7, 1),
                ExpiryDate = today.AddDays(-15), Cost = 95000m,
                LicenseKey = "KES-EDUC-2023-ABCD-1234",
                Notes = "ВНИМАНИЕ: Лицензия просрочена!"
            },
            new()
            {
                Name = "Visual Studio 2022 Professional", Developer = "Microsoft", Version = "17.9",
                Category = SoftwareCategory.Dev, LicenseType = LicenseType.Volume,
                TotalSeats = 50, PurchaseDate = new DateTime(2024, 3, 20),
                ExpiryDate = today.AddDays(280), Cost = 180000m,
                LicenseKey = "VS22P-XXXXX-XXXXX-XXXXX-XXXXX",
                Notes = "Для кафедры информационных технологий"
            },
            new()
            {
                Name = "Adobe Photoshop CC", Developer = "Adobe Inc.", Version = "25.0",
                Category = SoftwareCategory.Graphics, LicenseType = LicenseType.Subscription,
                TotalSeats = 30, PurchaseDate = new DateTime(2024, 6, 1),
                ExpiryDate = today.AddDays(25), Cost = 145000m,
                LicenseKey = "ADBE-PHCC-2024-XXXX",
                Notes = "Дизайнерская кафедра"
            },
            new()
            {
                Name = "AutoCAD 2024", Developer = "Autodesk", Version = "2024.1",
                Category = SoftwareCategory.Graphics, LicenseType = LicenseType.Volume,
                TotalSeats = 40, PurchaseDate = new DateTime(2023, 10, 15),
                ExpiryDate = today.AddDays(-45), Cost = 560000m,
                LicenseKey = "ACAD-2024-EDU-XXXX-YYYY",
                Notes = "Кафедра САПР — лицензия просрочена"
            },
            new()
            {
                Name = "1С:Предприятие 8.3", Developer = "1С", Version = "8.3.24",
                Category = SoftwareCategory.Office, LicenseType = LicenseType.Volume,
                TotalSeats = 25, PurchaseDate = new DateTime(2022, 5, 1),
                ExpiryDate = today.AddDays(195), Cost = 85000m,
                LicenseKey = "1C-ENT-83-EDUC-ZZZZ",
                Notes = "Кафедра бухгалтерского учёта"
            },
            new()
            {
                Name = "MATLAB R2024a", Developer = "MathWorks", Version = "R2024a",
                Category = SoftwareCategory.Dev, LicenseType = LicenseType.Subscription,
                TotalSeats = 35, PurchaseDate = new DateTime(2024, 4, 1),
                ExpiryDate = today.AddDays(365), Cost = 420000m,
                LicenseKey = "MLAB-2024-EDU-AAAA-BBBB",
                Notes = "Инженерные специальности"
            },
            new()
            {
                Name = "CorelDRAW Graphics Suite 2024", Developer = "Corel Corporation", Version = "2024",
                Category = SoftwareCategory.Graphics, LicenseType = LicenseType.Volume,
                TotalSeats = 20, PurchaseDate = new DateTime(2024, 2, 10),
                ExpiryDate = today.AddDays(310), Cost = 95000m,
                LicenseKey = "CDGS-2024-XXXX-YYYY",
                Notes = "Кафедра дизайна и мультимедиа"
            },
            new()
            {
                Name = "Dr.Web Enterprise Security Suite", Developer = "Доктор Веб", Version = "13.0",
                Category = SoftwareCategory.Antivirus, LicenseType = LicenseType.Volume,
                TotalSeats = 80, PurchaseDate = new DateTime(2024, 1, 1),
                ExpiryDate = today.AddDays(240), Cost = 68000m,
                LicenseKey = "DWEB-ENT-2024-CCCC-DDDD",
                Notes = "Резервный антивирус"
            },
            new()
            {
                Name = "Python 3.12 (Anaconda)", Developer = "Anaconda Inc.", Version = "2024.02",
                Category = SoftwareCategory.Dev, LicenseType = LicenseType.Freeware,
                TotalSeats = 999, PurchaseDate = new DateTime(2024, 3, 1),
                ExpiryDate = null, Cost = 0m,
                LicenseKey = "",
                Notes = "Свободная лицензия, без ограничений"
            },
            new()
            {
                Name = "Microsoft SQL Server 2022 Developer", Developer = "Microsoft", Version = "2022",
                Category = SoftwareCategory.Dev, LicenseType = LicenseType.Single,
                TotalSeats = 1, PurchaseDate = new DateTime(2023, 12, 1),
                ExpiryDate = null, Cost = 0m,
                LicenseKey = "SQLS-2022-DEV-FREE",
                Notes = "Бесплатная версия для разработки"
            },
            new()
            {
                Name = "Adobe Illustrator CC", Developer = "Adobe Inc.", Version = "28.0",
                Category = SoftwareCategory.Graphics, LicenseType = LicenseType.Subscription,
                TotalSeats = 15, PurchaseDate = new DateTime(2024, 6, 1),
                ExpiryDate = today.AddDays(25), Cost = 78000m,
                LicenseKey = "ADBE-AI-2024-XXXX",
                Notes = "Совместная подписка с Photoshop CC"
            },
            new()
            {
                Name = "VMware Workstation Pro", Developer = "VMware Inc.", Version = "17.5",
                Category = SoftwareCategory.Dev, LicenseType = LicenseType.Volume,
                TotalSeats = 20, PurchaseDate = new DateTime(2023, 8, 15),
                ExpiryDate = today.AddDays(120), Cost = 112000m,
                LicenseKey = "VMW-WKS-2023-EEEE-FFFF",
                Notes = "Кафедра информационных систем"
            },
            new()
            {
                Name = "WinRAR", Developer = "RARLAB", Version = "7.01",
                Category = SoftwareCategory.Other, LicenseType = LicenseType.Volume,
                TotalSeats = 200, PurchaseDate = new DateTime(2022, 1, 1),
                ExpiryDate = today.AddDays(-200), Cost = 12000m,
                LicenseKey = "RAR-EDU-200-GGGG",
                Notes = "Архиватор, лицензия просрочена"
            },
            new()
            {
                Name = "Cisco Packet Tracer", Developer = "Cisco Systems", Version = "8.2",
                Category = SoftwareCategory.Dev, LicenseType = LicenseType.Freeware,
                TotalSeats = 999, PurchaseDate = new DateTime(2024, 1, 1),
                ExpiryDate = null, Cost = 0m,
                LicenseKey = "",
                Notes = "Свободно для образовательных учреждений"
            },
            new()
            {
                Name = "Microsoft Project 2021", Developer = "Microsoft", Version = "2021",
                Category = SoftwareCategory.Office, LicenseType = LicenseType.Volume,
                TotalSeats = 10, PurchaseDate = new DateTime(2021, 9, 1),
                ExpiryDate = today.AddDays(400), Cost = 75000m,
                LicenseKey = "MPRJ-2021-EDU-HHHH",
                Notes = "Кафедра управления проектами"
            },
            new()
            {
                Name = "3DS Max 2024", Developer = "Autodesk", Version = "2024",
                Category = SoftwareCategory.Graphics, LicenseType = LicenseType.Subscription,
                TotalSeats = 12, PurchaseDate = new DateTime(2024, 5, 1),
                ExpiryDate = today.AddDays(8), Cost = 195000m,
                LicenseKey = "3DM-2024-EDU-IIII",
                Notes = "Архитектурный факультет — СРОЧНО продлить!"
            },
            new()
            {
                Name = "Ubuntu 22.04 LTS", Developer = "Canonical Ltd.", Version = "22.04",
                Category = SoftwareCategory.OS, LicenseType = LicenseType.Freeware,
                TotalSeats = 999, PurchaseDate = new DateTime(2022, 4, 22),
                ExpiryDate = null, Cost = 0m,
                LicenseKey = "",
                Notes = "Лаборатория Linux"
            },
            new()
            {
                Name = "Zoom Education", Developer = "Zoom Video Communications", Version = "6.2",
                Category = SoftwareCategory.Other, LicenseType = LicenseType.Subscription,
                TotalSeats = 300, PurchaseDate = new DateTime(2024, 9, 1),
                ExpiryDate = today.AddDays(300), Cost = 45000m,
                LicenseKey = "ZOOM-EDU-2024-JJJJ",
                Notes = "Онлайн-обучение и конференции"
            }
        };
        await context.Softwares.AddRangeAsync(softwares);
        await context.SaveChangesAsync();

        // --- Установки ---
        var rooms = new[] {
            "Аудитория 101", "Аудитория 102", "Аудитория 103",
            "Аудитория 201", "Аудитория 202", "Аудитория 203",
            "Лаборатория 104", "Лаборатория 205", "Лаборатория 215",
            "Кафедра ИТ", "Кафедра САПР", "Администрация"
        };

        var dbSoftwares = await context.Softwares.ToListAsync();
        var installations = new List<Installation>();
        var rnd = new Random(42);
        var adminUser = "Иванов А.Н.";

        void AddInstalls(Software sw, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var room = rooms[rnd.Next(rooms.Length)];
                var roomShort = room.Replace("Аудитория ", "A").Replace("Лаборатория ", "L")
                                    .Replace("Кафедра ИТ", "KIT").Replace("Кафедра САПР", "KSAPR")
                                    .Replace("Администрация", "ADM");
                installations.Add(new Installation
                {
                    SoftwareId = sw.Id,
                    ComputerName = $"PC-{roomShort}-{(i + 1):D2}",
                    Room = room,
                    InstalledDate = sw.PurchaseDate.AddDays(rnd.Next(1, 60)),
                    InstalledBy = adminUser,
                    IsActive = true
                });
            }
        }

        var win11 = dbSoftwares.First(s => s.Name == "Windows 11 Pro");
        AddInstalls(win11, 95);

        var office = dbSoftwares.First(s => s.Name == "Microsoft Office 365 EDU");
        AddInstalls(office, 150);

        var kas = dbSoftwares.First(s => s.Name == "Kaspersky Endpoint Security");
        AddInstalls(kas, 120);

        var vs = dbSoftwares.First(s => s.Name == "Visual Studio 2022 Professional");
        AddInstalls(vs, 38);

        var ps = dbSoftwares.First(s => s.Name == "Adobe Photoshop CC");
        AddInstalls(ps, 22);

        var acad = dbSoftwares.First(s => s.Name == "AutoCAD 2024");
        AddInstalls(acad, 35);

        var oneC = dbSoftwares.First(s => s.Name == "1С:Предприятие 8.3");
        AddInstalls(oneC, 18);

        var matlab = dbSoftwares.First(s => s.Name == "MATLAB R2024a");
        AddInstalls(matlab, 28);

        var corel = dbSoftwares.First(s => s.Name == "CorelDRAW Graphics Suite 2024");
        AddInstalls(corel, 12);

        var drweb = dbSoftwares.First(s => s.Name == "Dr.Web Enterprise Security Suite");
        AddInstalls(drweb, 45);

        var python = dbSoftwares.First(s => s.Name == "Python 3.12 (Anaconda)");
        AddInstalls(python, 80);

        var vmware = dbSoftwares.First(s => s.Name == "VMware Workstation Pro");
        AddInstalls(vmware, 15);

        var cpt = dbSoftwares.First(s => s.Name == "Cisco Packet Tracer");
        AddInstalls(cpt, 60);

        var ai = dbSoftwares.First(s => s.Name == "Adobe Illustrator CC");
        AddInstalls(ai, 8);

        var max3d = dbSoftwares.First(s => s.Name == "3DS Max 2024");
        AddInstalls(max3d, 10);

        await context.Installations.AddRangeAsync(installations);
        await context.SaveChangesAsync();
    }
}
