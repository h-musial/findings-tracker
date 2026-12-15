using FindingsTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FindingsTracker.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Finding> Findings => Set<Finding>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Finding>(entity =>
        {
            entity.Property(f => f.Title).IsRequired().HasMaxLength(200);
            entity.Property(f => f.Target).IsRequired().HasMaxLength(2048);
            entity.Property(f => f.Severity).HasConversion<string>().HasMaxLength(20);
            entity.Property(f => f.Status).HasConversion<string>().HasMaxLength(20);
        });
    }
}