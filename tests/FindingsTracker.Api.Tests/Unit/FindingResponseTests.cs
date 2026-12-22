using FindingsTracker.Api.Dtos;
using FindingsTracker.Api.Models;

namespace FindingsTracker.Api.Tests.Unit;

public class FindingResponseTests
{
    [Fact]
    public void From_CopiesEveryField()
    {
        // Arrange
        var created = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var finding = new Finding
        {
            Id = 7,
            Title = "Missing CSP header",
            Target = "https://example.com",
            Severity = Severity.High,
            Status = FindingStatus.InProgress,
            CreatedAt = created
        };

        // Act
        var response = FindingResponse.From(finding);

        // Assert
        Assert.Equal(7, response.Id);
        Assert.Equal("Missing CSP header", response.Title);
        Assert.Equal("https://example.com", response.Target);
        Assert.Equal(Severity.High, response.Severity);
        Assert.Equal(FindingStatus.InProgress, response.Status);
        Assert.Equal(created, response.CreatedAt);
    }

    [Theory]
    [InlineData(Severity.Info)]
    [InlineData(Severity.Low)]
    [InlineData(Severity.Medium)]
    [InlineData(Severity.High)]
    [InlineData(Severity.Critical)]
    public void From_KeepsEverySeverity(Severity severity)
    {
        var response = FindingResponse.From(new Finding { Severity = severity });

        Assert.Equal(severity, response.Severity);
    }
}
