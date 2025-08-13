namespace CareNotes.Domain.Entities;

public enum DNACPRStatus
{
    Unknown = 0,
    NotApplicable = 1,
    NotInPlace = 2,
    InPlace = 3
}

public enum TreatmentEscalationLevel
{
    Unknown = 0,
    WardBased = 1,
    HDU = 2,
    ICU = 3,
    Other = 4
}

public enum PreferredContactMethod
{
    Unknown = 0,
    Phone = 1,
    Email = 2,
    SMS = 3
}
