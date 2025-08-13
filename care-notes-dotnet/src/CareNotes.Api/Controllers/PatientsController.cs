using CareNotes.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareNotes.Api.Controllers;

public sealed class PatientsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Details(string id)
    {
        var patient = await db.Patients.FirstOrDefaultAsync(p => p.HospitalId == id && p.IsActive);
        if (patient == null) return NotFound();

        var notes = await db.Notes
            .Where(n => n.PatientId == patient.Id)
            .OrderByDescending(n => n.TimestampUtc)
            .Select(n => new NoteVm
            {
                TimestampUtc = n.TimestampUtc,
                Staff = n.StaffName,
                Text = n.NoteText,
                IsNew = !n.IsPdfNote
            })
            .ToListAsync();

        var clinical = await db.PatientClinicalStatuses
            .Where(s => s.PatientId == patient.Id)
            .OrderByDescending(s => s.EffectiveFromUtc)
            .FirstOrDefaultAsync();

        var contacts = await db.PatientContacts
            .Where(c => c.PatientId == patient.Id)
            .OrderByDescending(c => c.IsPrimary)
            .ThenByDescending(c => c.IsNextOfKin)
            .ToListAsync();

        var vm = new PatientDetailsVm
        {
            PatientId = patient.HospitalId,
            Name = patient.Name,
            Ward = patient.CurrentWard,
            Dob = patient.Dob,
            PdfCreationTime = DateTime.UtcNow, // placeholder: map if needed
            Notes = notes,
            Clinical = clinical,
            Contacts = contacts
        };
        return View(vm);
    }
}

public sealed class PatientDetailsVm
{
    public string PatientId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Ward { get; set; } = string.Empty;
    public DateOnly? Dob { get; set; }
    public DateTime PdfCreationTime { get; set; }
    public List<NoteVm> Notes { get; set; } = new();
    public CareNotes.Domain.Entities.PatientClinicalStatus? Clinical { get; set; }
    public List<CareNotes.Domain.Entities.PatientContact> Contacts { get; set; } = new();
}

public sealed class NoteVm
{
    public DateTime TimestampUtc { get; set; }
    public string Staff { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsNew { get; set; }
}
