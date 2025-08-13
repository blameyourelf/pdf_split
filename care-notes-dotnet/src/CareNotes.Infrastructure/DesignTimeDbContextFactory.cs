using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CareNotes.Infrastructure;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Minimal, self-contained design-time factory: use a sensible local default
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        var conn = "Server=localhost,14333;Database=CareNotes;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;";
        optionsBuilder.UseSqlServer(conn);
        return new AppDbContext(optionsBuilder.Options);
    }
}
