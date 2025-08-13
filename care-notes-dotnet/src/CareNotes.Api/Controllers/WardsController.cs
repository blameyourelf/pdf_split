using CareNotes.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CareNotes.Api.Controllers;

public sealed class WardsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var wards = await db.Wards
            .OrderBy(w => w.WardNumber)
            .Select(w => new WardVm
            {
                WardNumber = w.WardNumber,
                DisplayName = w.DisplayName,
                PatientCount = db.Patients.Count(p => p.CurrentWard == w.WardNumber),
                LastUpdatedUtc = w.LastUpdatedUtc
            })
            .ToListAsync();
        return View(wards);
    }

    public async Task<IActionResult> Details(string id)
    {
        var ward = await db.Wards.FirstOrDefaultAsync(w => w.WardNumber == id);
        if (ward == null) return NotFound();

        var patients = await db.Patients
            .Where(p => p.CurrentWard == id && p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new PatientRowVm
            {
                HospitalId = p.HospitalId,
                Name = p.Name,
                Dob = p.Dob,
                SimilarNames = false // placeholder: compute in memory if desired
            })
            .ToListAsync();

        var vm = new WardDetailsVm
        {
            WardNumber = ward.WardNumber,
            DisplayName = ward.DisplayName,
            LastUpdatedUtc = ward.LastUpdatedUtc,
            Patients = patients
        };
        return View(vm);
    }
}

public sealed class WardVm
{
    public string WardNumber { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int PatientCount { get; set; }
    public DateTime LastUpdatedUtc { get; set; }
}

public sealed class WardDetailsVm
{
    public string WardNumber { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public DateTime LastUpdatedUtc { get; set; }
    public List<PatientRowVm> Patients { get; set; } = new();
}

public sealed class PatientRowVm
{
    public string HospitalId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateOnly? Dob { get; set; }
    public bool SimilarNames { get; set; }
}
