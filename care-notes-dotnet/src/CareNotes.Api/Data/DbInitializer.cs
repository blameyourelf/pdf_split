using CareNotes.Domain.Entities;
using CareNotes.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CareNotes.Api.Data;

public static class DbInitializer
{
    public static async Task EnsureMigratedAndSeededAsync(this IApplicationBuilder app, ILogger logger)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // For local dev: create schema if missing (no migrations required)
        await db.Database.EnsureCreatedAsync();

        if (!await db.Wards.AnyAsync())
        {
            var now = DateTime.UtcNow;
            db.Wards.AddRange(
                new Ward { WardNumber = "Rose", DisplayName = "Ward Rose", LastUpdatedUtc = now, CreatedAtUtc = now },
                new Ward { WardNumber = "Willow", DisplayName = "Ward Willow", LastUpdatedUtc = now, CreatedAtUtc = now }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Patients.AnyAsync())
        {
            var now = DateTime.UtcNow;
            db.Patients.AddRange(
                new Patient { HospitalId = "H123", Name = "John Smith", Dob = new DateOnly(1970,1,1), CurrentWard = "Rose", CreatedAtUtc = now, UpdatedAtUtc = now },
                new Patient { HospitalId = "H456", Name = "Mary Johnson", Dob = new DateOnly(1965,5,20), CurrentWard = "Willow", CreatedAtUtc = now, UpdatedAtUtc = now }
            );
            await db.SaveChangesAsync();
        }
    }
}
