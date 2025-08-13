using CareNotes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CareNotes.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Ward> Wards => Set<Ward>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<PatientContact> PatientContacts => Set<PatientContact>();
    public DbSet<PatientClinicalStatus> PatientClinicalStatuses => Set<PatientClinicalStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasIndex(p => p.HospitalId)
            .IsUnique();

        modelBuilder.Entity<Ward>()
            .HasIndex(w => w.WardNumber)
            .IsUnique();

        modelBuilder.Entity<Note>()
            .HasIndex(n => new { n.PatientId, n.TimestampUtc });

        modelBuilder.Entity<AuditLog>()
            .HasIndex(a => a.TimestampUtc);

        modelBuilder.Entity<PatientContact>()
            .HasIndex(c => new { c.PatientId, c.IsNextOfKin });

        modelBuilder.Entity<PatientClinicalStatus>()
            .HasIndex(s => new { s.PatientId, s.EffectiveToUtc });

        base.OnModelCreating(modelBuilder);
    }
}
