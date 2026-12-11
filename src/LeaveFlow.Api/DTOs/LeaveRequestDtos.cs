using System.ComponentModel.DataAnnotations;
using LeaveFlow.Api.Entities;

namespace LeaveFlow.Api.DTOs;

public record CreateLeaveRequestDto(
    [Required] LeaveType LeaveType,
    [Required] DateOnly StartDate,
    [Required] DateOnly EndDate,
    [Required, MaxLength(500)] string Reason
);

public record LeaveDecisionDto(
    [Required] bool Approve,
    [MaxLength(500)] string? Comment
);

public record LeaveRequestResponse(
    int Id,
    int EmployeeId,
    string EmployeeName,
    string LeaveType,
    DateOnly StartDate,
    DateOnly EndDate,
    string Reason,
    string Status,
    int? ReviewedById,
    string? ReviewedByName,
    string? ReviewerComment,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc
);

public record AuditLogResponse(
    long Id,
    string EntityName,
    int EntityId,
    string Action,
    string? OldValue,
    string? NewValue,
    int PerformedByUserId,
    string PerformedByName,
    DateTime TimestampUtc
);
