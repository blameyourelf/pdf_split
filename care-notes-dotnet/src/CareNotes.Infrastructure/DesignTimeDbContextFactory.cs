using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CareNotes.Infrastructure;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Fallback configuration for design-time tools
        var builder = new ConfigurationBuilder()
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables();

        var configuration = builder.Build();
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        var conn = configuration.GetConnectionString("Default")
                   ?? "Server=localhost,14333;Database=CareNotes;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;";

        optionsBuilder.UseSqlServer(conn);
        return new AppDbContext(optionsBuilder.Options);
    }
}
