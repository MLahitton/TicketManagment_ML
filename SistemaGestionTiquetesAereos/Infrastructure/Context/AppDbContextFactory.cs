using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AirlineTicketSystem.Infrastructure.Context;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = ResolveConnectionString();
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string ResolveConnectionString()
    {
        var environmentConnection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        if (!string.IsNullOrWhiteSpace(environmentConnection))
        {
            return environmentConnection;
        }

        var currentDirectory = Directory.GetCurrentDirectory();
        var candidatePaths = new[]
        {
            Path.Combine(currentDirectory, "Api", "appsettings.json"),
            Path.Combine(currentDirectory, "appsettings.json"),
            Path.Combine(currentDirectory, "..", "Api", "appsettings.json")
        };

        var appsettingsPath = candidatePaths.FirstOrDefault(File.Exists);
        if (string.IsNullOrWhiteSpace(appsettingsPath))
        {
            throw new InvalidOperationException(
                "Could not find appsettings.json for design-time DbContext creation. " +
                "Set ConnectionStrings__DefaultConnection environment variable.");
        }

        var json = File.ReadAllText(appsettingsPath);
        using var document = JsonDocument.Parse(json);

        if (!document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings) ||
            !connectionStrings.TryGetProperty("DefaultConnection", out var defaultConnection) ||
            string.IsNullOrWhiteSpace(defaultConnection.GetString()))
        {
            throw new InvalidOperationException(
                "DefaultConnection was not found in appsettings.json. " +
                "Set ConnectionStrings__DefaultConnection environment variable.");
        }

        return defaultConnection.GetString()!;
    }
}
