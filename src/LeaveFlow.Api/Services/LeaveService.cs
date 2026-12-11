using LeaveFlow.Api.Data;
using LeaveFlow.Api.DTOs;
using LeaveFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Api.Services;

public class LeaveService : ILeaveService
{
    private readonly AppDbContext _db;

    public LeaveService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<LeaveRequestResponse>> GetMyLeavesAsync(int employeeId, int page, int pageSize)
    {
        return await _db.LeaveRequests
            .AsNoTracking()
            .Include(l => l.Employee)
            .Include(l => l.ReviewedBy)
            .Where(l => l.EmployeeId == employeeId)
            .OrderByDescending(l => l.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => MapToResponse(l))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<LeaveRequestResponse>> GetPendingForReviewerAsync(int reviewerId, bool isAdmin, int page, int pageSize)
    {
        var query = _db.LeaveRequests
            .AsNoTracking()
            .Include(l => l.Employee)
            .Include(l => l.ReviewedBy)
            .Where(l => l.Status == LeaveStatus.Pending);

        if (!isAdmin)
        {
            query = query.Where(l => l.Employee.ManagerId == reviewerId);
        }

        return await query
            .OrderBy(l => l.StartDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => MapToResponse(l))
            .ToListAsync();
    }

    public async Task<LeaveRequestResponse> SubmitLeaveAsync(int employeeId, CreateLeaveRequestDto dto)
    {
        if (dto.EndDate < dto.StartDate)
            throw new ArgumentException("EndDate cannot be earlier than StartDate.");

        var hasOverlap = await _db.LeaveRequests.AnyAsync(l =>
            l.EmployeeId == employeeId &&
            (l.Status == LeaveStatus.Pending || l.Status == LeaveStatus.Approved) &&
            l.StartDate <= dto.EndDate &&
            l.EndDate >= dto.StartDate);

        if (hasOverlap)
            throw new InvalidOperationException("You already have a pending or approved leave overlapping these dates.");

        var entity = new LeaveRequest
        {
            EmployeeId = employeeId,
            LeaveType = dto.LeaveType,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason.Trim(),
            Status = LeaveStatus.Pending
        };

        _db.LeaveRequests.Add(entity);
        await _db.SaveChangesAsync();

        _db.AuditLogs.Add(new AuditLog
        {
            EntityName = nameof(LeaveRequest),
            EntityId = entity.Id,
            Action = "Submitted",
            OldValue = null,
            NewValue = LeaveStatus.Pending.ToString(),
            PerformedByUserId = employeeId
        });
        await _db.SaveChangesAsync();

        var loaded = await _db.LeaveRequests
            .AsNoTracking()
            .Include(l => l.Employee)
            .Include(l => l.ReviewedBy)
            .FirstAsync(l => l.Id == entity.Id);

        return MapToResponse(loaded);
    }

    public async Task<LeaveRequestResponse> DecideLeaveAsync(int leaveId, int reviewerId, bool isAdmin, LeaveDecisionDto dto)
    {
        var entity = await _db.LeaveRequests
            .Include(l => l.Employee)
            .Include(l => l.ReviewedBy)
            .FirstOrDefaultAsync(l => l.Id == leaveId)
            ?? throw new KeyNotFoundException($"LeaveRequest {leaveId} was not found.");

        if (!isAdmin && entity.Employee.ManagerId != reviewerId)
            throw new UnauthorizedAccessException("You can only review leave requests for your direct reports.");

        if (entity.Status != LeaveStatus.Pending)
            throw new InvalidOperationException($"Cannot review a leave request in '{entity.Status}' status.");

        if (!dto.Approve && string.IsNullOrWhiteSpace(dto.Comment))
            throw new ArgumentException("A reviewer comment is required when rejecting a leave request.");

        var oldStatus = entity.Status;
        var newStatus = dto.Approve ? LeaveStatus.Approved : LeaveStatus.Rejected;

        entity.Status = newStatus;
        entity.ReviewedById = reviewerId;
        entity.ReviewerComment = dto.Comment?.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        _db.AuditLogs.Add(new AuditLog
        {
            EntityName = nameof(LeaveRequest),
            EntityId = entity.Id,
            Action = dto.Approve ? "Approved" : "Rejected",
            OldValue = oldStatus.ToString(),
            NewValue = newStatus.ToString(),
            PerformedByUserId = reviewerId
        });

        await _db.SaveChangesAsync();

        var reviewer = await _db.Users.AsNoTracking().FirstAsync(u => u.Id == reviewerId);
        entity.ReviewedBy = reviewer;
        return MapToResponse(entity);
    }

    public async Task CancelLeaveAsync(int leaveId, int employeeId)
    {
        var entity = await _db.LeaveRequests.FirstOrDefaultAsync(l => l.Id == leaveId)
            ?? throw new KeyNotFoundException($"LeaveRequest {leaveId} was not found.");

        if (entity.EmployeeId != employeeId)
            throw new UnauthorizedAccessException("You can only cancel your own leave requests.");

        if (entity.Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be cancelled.");

        var oldStatus = entity.Status;
        entity.Status = LeaveStatus.Cancelled;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        _db.AuditLogs.Add(new AuditLog
        {
            EntityName = nameof(LeaveRequest),
            EntityId = entity.Id,
            Action = "Cancelled",
            OldValue = oldStatus.ToString(),
            NewValue = LeaveStatus.Cancelled.ToString(),
            PerformedByUserId = employeeId
        });

        await _db.SaveChangesAsync();
    }

    private static LeaveRequestResponse MapToResponse(LeaveRequest l) => new(
        l.Id,
        l.EmployeeId,
        l.Employee.FullName,
        l.LeaveType.ToString(),
        l.StartDate,
        l.EndDate,
        l.Reason,
        l.Status.ToString(),
        l.ReviewedById,
        l.ReviewedBy?.FullName,
        l.ReviewerComment,
        l.CreatedAtUtc,
        l.UpdatedAtUtc
    );
}
