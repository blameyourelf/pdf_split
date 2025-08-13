using CareNotes.Infrastructure;
using CareNotes.Api.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

// EF Core SQL Server
var connString = builder.Configuration.GetConnectionString("Default")
                 ?? "Server=localhost,14333;Database=CareNotes;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connString));

// MVC + Swagger
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseStaticFiles();

// Auto-migrate and seed for local dev/testing
await app.EnsureMigratedAndSeededAsync(app.Logger);

// Health endpoint
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

// Simple patients list (no auth yet; for local testing)
app.MapGet("/api/patients", async (AppDbContext db) =>
{
    var patients = await db.Patients
        .OrderBy(p => p.Name)
        .Select(p => new { p.Id, p.HospitalId, p.Name, p.CurrentWard })
        .ToListAsync();
    return Results.Ok(patients);
});

// MVC routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Wards}/{action=Index}/{id?}");

app.Run();
