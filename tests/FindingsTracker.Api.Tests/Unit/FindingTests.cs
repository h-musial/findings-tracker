using FindingsTracker.Api.Models;

namespace FindingsTracker.Api.Tests.Unit;

public class FindingTests
{
    [Fact]
    public void NewFinding_DefaultsToOpenAndCurrentUtcTime()
    {
        // Arrange and Act
        var finding = new Finding();

        // Assert
        Assert.Equal(FindingStatus.Open, finding.Status);
        Assert.Equal(DateTimeKind.Utc, finding.CreatedAt.Kind);
        Assert.InRange(finding.CreatedAt, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(1));
    }
}
