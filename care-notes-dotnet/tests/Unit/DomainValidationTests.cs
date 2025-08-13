using CareNotes.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace CareNotes.UnitTests;

public class DomainValidationTests
{
    [Fact]
    public void Enums_Should_Default_To_Unknown()
    {
        var status = new PatientClinicalStatus();
        status.DNACPRStatus.Should().Be(DNACPRStatus.Unknown);
        status.TreatmentEscalationLevel.Should().Be(TreatmentEscalationLevel.Unknown);
    }
}
