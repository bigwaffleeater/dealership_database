using DealershipService.Models;
using Microsoft.EntityFrameworkCore;

namespace DealershipService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
    public DbSet<LaborLine> LaborLines => Set<LaborLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.PhoneNumber)
            .IsUnique();

        modelBuilder.Entity<Vehicle>()
            .HasIndex(v => v.VIN)
            .IsUnique();

        modelBuilder.Entity<RepairOrder>()
            .HasIndex(ro => ro.RONumber)
            .IsUnique();

        modelBuilder.Entity<LaborLine>()
            .HasIndex(l => new { l.RepairOrderId, l.LineNumber })
            .IsUnique();
    }
}