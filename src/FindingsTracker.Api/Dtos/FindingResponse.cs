using FindingsTracker.Api.Models;

namespace FindingsTracker.Api.Dtos;

public record FindingResponse(
    int Id,
    string Title,
    string Target,
    Severity Severity,
    FindingStatus Status,
    DateTime CreatedAt)
{
    public static FindingResponse From(Finding f) =>
        new(f.Id, f.Title, f.Target, f.Severity, f.Status, f.CreatedAt);
}
