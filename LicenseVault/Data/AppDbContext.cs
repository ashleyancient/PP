using LicenseVault.Models;
using Microsoft.EntityFrameworkCore;

namespace LicenseVault.Data;

public class AppDbContext : DbContext
{
    public DbSet<Software> Softwares { get; set; }
    public DbSet<Installation> Installations { get; set; }
    public DbSet<LicenseAlert> Alerts { get; set; }
    public DbSet<User> Users { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Software>(e =>
        {
            e.HasIndex(s => s.Name);
            e.Property(s => s.Cost).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Installation>(e =>
        {
            e.HasOne(i => i.Software)
             .WithMany(s => s.Installations)
             .HasForeignKey(i => i.SoftwareId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LicenseAlert>(e =>
        {
            e.HasOne(a => a.Software)
             .WithMany(s => s.Alerts)
             .HasForeignKey(a => a.SoftwareId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
