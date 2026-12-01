using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Mvp.Infrastructure.Persistence;
using Npgsql;

namespace Mvp.Api.Tests;

/// <summary>
/// Поднимает реальное приложение поверх отдельной тестовой базы.
/// Схему применяет сам, поэтому тесты не зависят от ручного dotnet ef database update.
/// </summary>
public sealed class MvpApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string ConnectionStringEnvironmentVariable = "ConnectionStrings__Default";
    private const string TestDatabaseName = "mvp_db_test";

    private static readonly Lazy<string> TestConnectionString = new(BuildTestConnectionString);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.UseSetting("ConnectionStrings:Default", TestConnectionString.Value);
        builder.UseEnvironment(Environments.Development);
    }

    /// <summary>
    /// Вызывается один раз на коллекцию: пересоздаёт схему тестовой базы перед прогоном.
    /// </summary>
    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();
    }

    /// <summary>
    /// Освобождение хоста делает сам WebApplicationFactory (IAsyncDisposable);
    /// xUnit-овскому IAsyncLifetime нужен одноимённый метод с другим возвращаемым типом.
    /// </summary>
    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    private static string BuildTestConnectionString()
    {
        var baseConnectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);

        if (string.IsNullOrWhiteSpace(baseConnectionString))
        {
            throw new InvalidOperationException(
                $"Не задана переменная окружения {ConnectionStringEnvironmentVariable}. " +
                "API-тесты работают на реальном PostgreSQL.");
        }

        var builder = new NpgsqlConnectionStringBuilder(baseConnectionString)
        {
            Database = TestDatabaseName
        };

        EnsureDatabaseExists(builder);

        return builder.ConnectionString;
    }

    private static void EnsureDatabaseExists(NpgsqlConnectionStringBuilder connectionString)
    {
        var maintenance = new NpgsqlConnectionStringBuilder(connectionString.ConnectionString)
        {
            Database = "postgres",
            Pooling = false
        };

        using var connection = new NpgsqlConnection(maintenance.ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1 FROM pg_database WHERE datname = @name";
        command.Parameters.AddWithValue("name", TestDatabaseName);

        if (command.ExecuteScalar() is not null)
        {
            return;
        }

        command.CommandText = $"CREATE DATABASE \"{TestDatabaseName}\"";
        command.ExecuteNonQuery();
    }
}
