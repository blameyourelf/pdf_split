namespace CareNotes.Domain.Entities;

public sealed class User
{
    public int Id { get; set; }
    public string? AadObjectId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = "viewer"; // admin|clinician|viewer
    public bool IsActive { get; set; } = true;
}

public sealed class Patient
{
    public int Id { get; set; }
    public string HospitalId { get; set; } = string.Empty; // unique
    public string Name { get; set; } = string.Empty;
    public DateOnly? Dob { get; set; }
    public string CurrentWard { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public List<Note> Notes { get; set; } = new();
    public List<PatientContact> Contacts { get; set; } = new();
    public List<PatientClinicalStatus> ClinicalStatuses { get; set; } = new();
}

public sealed class Ward
{
    public int Id { get; set; }
    public string WardNumber { get; set; } = string.Empty; // unique
    public string DisplayName { get; set; } = string.Empty;
    public DateTime LastUpdatedUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class Note
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public int? OwnerUserId { get; set; }
    public User? OwnerUser { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public string NoteText { get; set; } = string.Empty;
    public string WardId { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; }
    public bool IsPdfNote { get; set; }
}

public sealed class AuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? PatientIdContext { get; set; }
    public DateTime TimestampUtc { get; set; }
    public string? Route { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}

public sealed class PatientContact
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public PreferredContactMethod PreferredContactMethod { get; set; }
    public bool IsNextOfKin { get; set; }
    public bool IsPrimary { get; set; }
    public bool ConsentToContact { get; set; }
    public DateTime? LastVerifiedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public sealed class PatientClinicalStatus
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public DNACPRStatus DNACPRStatus { get; set; } = DNACPRStatus.Unknown;
    public string? DNACPRDetails { get; set; }
    public string? DNACPRDocumentUrl { get; set; }
    public DateTime? DNACPRLastReviewedAtUtc { get; set; }

    public TreatmentEscalationLevel TreatmentEscalationLevel { get; set; } = TreatmentEscalationLevel.Unknown;
    public string? TreatmentEscalationNotes { get; set; }
    public string? TEPDocumentUrl { get; set; }
    public DateTime? TEPLastReviewedAtUtc { get; set; }

    public DateTime? EffectiveFromUtc { get; set; }
    public DateTime? EffectiveToUtc { get; set; }

    public int? CreatedByUserId { get; set; }
    public int? UpdatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
