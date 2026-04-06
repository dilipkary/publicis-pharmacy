using Microsoft.EntityFrameworkCore;
using PharmacyApi.Models;

namespace PharmacyApi.Data;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options)
        : base(options) { }

    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medicine>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.FullName).HasMaxLength(200).IsRequired();
            e.Property(m => m.Brand).HasMaxLength(100);
            e.Property(m => m.Notes).HasMaxLength(500);
            e.Property(m => m.Price).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Sale>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.MedicineName).HasMaxLength(200);
            e.Property(s => s.UnitPrice).HasColumnType("decimal(18,2)");
            e.Ignore(s => s.TotalPrice);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Username).HasMaxLength(100).IsRequired();
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();
            e.Property(u => u.Role).HasMaxLength(50);
        });
    }
}
