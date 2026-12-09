namespace FindingsTracker.Api.Models;

public enum Severity { Info, Low, Medium, High, Critical }

public enum FindingStatus { Open, InProgress, Resolved, AcceptedRisk, FalsePositive }

public class Finding
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;   // the URL or host the finding is about
    public Severity Severity { get; set; }
    public FindingStatus Status { get; set; } = FindingStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
