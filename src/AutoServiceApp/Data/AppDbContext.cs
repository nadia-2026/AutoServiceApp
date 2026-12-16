using AutoServiceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<ServiceEntry> ServiceEntries => Set<ServiceEntry>();

    public static string DatabaseDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AutoServiceApp");

    public static string DatabasePath { get; } = Path.Combine(DatabaseDirectory, "autoservice.db");

    public static string ConnectionString { get; } = $"Data Source={DatabasePath}";

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            Directory.CreateDirectory(DatabaseDirectory);
            optionsBuilder.UseSqlite(ConnectionString);
        }
    }
}
