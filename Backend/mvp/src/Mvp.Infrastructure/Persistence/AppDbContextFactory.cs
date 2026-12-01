using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Mvp.Infrastructure.Persistence;

/// <summary>
/// Позволяет командам dotnet ef (migrations add/update) работать без запуска API и без
/// реальной строки подключения: EF использует эту фабрику вместо Program.
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string DesignTimeConnectionString =
        "Host=localhost;Port=5432;Database=mvp_db;Username=postgres;Password=design-time-placeholder";

    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(DesignTimeConnectionString)
            .Options;

        return new AppDbContext(options);
    }
}
