namespace LeaveFlow.Api.Entities;

public class AuditLog
{
    public long Id { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public int PerformedByUserId { get; set; }
    public AppUser PerformedByUser { get; set; } = null!;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
