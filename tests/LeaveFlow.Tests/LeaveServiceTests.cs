using Xunit;
using LeaveFlow.Api.Data;
using LeaveFlow.Api.DTOs;
using LeaveFlow.Api.Entities;
using LeaveFlow.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Tests;

public class LeaveServiceTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<(AppUser Manager, AppUser Employee, AppUser OtherManager)> SeedUsersAsync(AppDbContext db)
    {
        var manager = new AppUser
        {
            FullName = "Priya Sharma",
            Email = "priya@leaveflow.local",
            PasswordHash = "hash",
            Role = UserRole.Manager
        };
        var otherManager = new AppUser
        {
            FullName = "Amit Patel",
            Email = "amit@leaveflow.local",
            PasswordHash = "hash",
            Role = UserRole.Manager
        };
        db.Users.AddRange(manager, otherManager);
        await db.SaveChangesAsync();

        var employee = new AppUser
        {
            FullName = "Rohan Verma",
            Email = "rohan@leaveflow.local",
            PasswordHash = "hash",
            Role = UserRole.Employee,
            ManagerId = manager.Id
        };
        db.Users.Add(employee);
        await db.SaveChangesAsync();

        return (manager, employee, otherManager);
    }

    [Fact]
    public async Task SubmitLeaveAsync_CreatesPendingLeaveAndAuditLog()
    {
        await using var db = CreateDbContext();
        var (_, employee, _) = await SeedUsersAsync(db);
        var service = new LeaveService(db);

        var result = await service.SubmitLeaveAsync(employee.Id, new CreateLeaveRequestDto(
            LeaveType.Casual,
            new DateOnly(2026, 5, 10),
            new DateOnly(2026, 5, 12),
            "Family function"
        ));

        Assert.Equal("Pending", result.Status);
        Assert.Equal(employee.Id, result.EmployeeId);
        Assert.Single(db.AuditLogs);
        Assert.Equal("Submitted", db.AuditLogs.Single().Action);
    }

    [Fact]
    public async Task SubmitLeaveAsync_ThrowsConflict_WhenDatesOverlap()
    {
        await using var db = CreateDbContext();
        var (_, employee, _) = await SeedUsersAsync(db);
        var service = new LeaveService(db);

        await service.SubmitLeaveAsync(employee.Id, new CreateLeaveRequestDto(
            LeaveType.Earned,
            new DateOnly(2026, 6, 1),
            new DateOnly(2026, 6, 5),
            "Vacation"
        ));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.SubmitLeaveAsync(employee.Id, new CreateLeaveRequestDto(
                LeaveType.Sick,
                new DateOnly(2026, 6, 4),
                new DateOnly(2026, 6, 6),
                "Overlap test"
            )));
    }

    [Fact]
    public async Task DecideLeaveAsync_ApprovesRequest_AndLogsAuditEntry()
    {
        await using var db = CreateDbContext();
        var (manager, employee, _) = await SeedUsersAsync(db);
        var service = new LeaveService(db);

        var leave = await service.SubmitLeaveAsync(employee.Id, new CreateLeaveRequestDto(
            LeaveType.Casual,
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 7, 2),
            "Personal work"
        ));

        var decided = await service.DecideLeaveAsync(leave.Id, manager.Id, isAdmin: false, new LeaveDecisionDto(true, "Approved"));

        Assert.Equal("Approved", decided.Status);
        Assert.Equal(manager.Id, decided.ReviewedById);
        Assert.Equal(2, db.AuditLogs.Count());
        Assert.Contains(db.AuditLogs, a => a.Action == "Approved" && a.OldValue == "Pending" && a.NewValue == "Approved");
    }

    [Fact]
    public async Task DecideLeaveAsync_ThrowsForbidden_WhenReviewerIsNotEmployeeManager()
    {
        await using var db = CreateDbContext();
        var (_, employee, otherManager) = await SeedUsersAsync(db);
        var service = new LeaveService(db);

        var leave = await service.SubmitLeaveAsync(employee.Id, new CreateLeaveRequestDto(
            LeaveType.Sick,
            new DateOnly(2026, 8, 10),
            new DateOnly(2026, 8, 11),
            "Fever"
        ));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.DecideLeaveAsync(leave.Id, otherManager.Id, isAdmin: false, new LeaveDecisionDto(true, null)));
    }

    [Fact]
    public async Task DecideLeaveAsync_ThrowsBadRequest_WhenRejectingWithoutComment()
    {
        await using var db = CreateDbContext();
        var (manager, employee, _) = await SeedUsersAsync(db);
        var service = new LeaveService(db);

        var leave = await service.SubmitLeaveAsync(employee.Id, new CreateLeaveRequestDto(
            LeaveType.Earned,
            new DateOnly(2026, 9, 1),
            new DateOnly(2026, 9, 3),
            "Travel"
        ));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.DecideLeaveAsync(leave.Id, manager.Id, isAdmin: false, new LeaveDecisionDto(false, "   ")));
    }

    [Fact]
    public async Task CancelLeaveAsync_CancelsPending_AndBlocksApprovedCancellation()
    {
        await using var db = CreateDbContext();
        var (manager, employee, _) = await SeedUsersAsync(db);
        var service = new LeaveService(db);

        var pending = await service.SubmitLeaveAsync(employee.Id, new CreateLeaveRequestDto(
            LeaveType.Casual,
            new DateOnly(2026, 10, 1),
            new DateOnly(2026, 10, 2),
            "Errand"
        ));
        await service.CancelLeaveAsync(pending.Id, employee.Id);
        var cancelledEntity = await db.LeaveRequests.FindAsync(pending.Id);
        Assert.Equal(LeaveStatus.Cancelled, cancelledEntity!.Status);

        var toApprove = await service.SubmitLeaveAsync(employee.Id, new CreateLeaveRequestDto(
            LeaveType.Casual,
            new DateOnly(2026, 10, 10),
            new DateOnly(2026, 10, 11),
            "Trip"
        ));
        await service.DecideLeaveAsync(toApprove.Id, manager.Id, isAdmin: false, new LeaveDecisionDto(true, "OK"));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CancelLeaveAsync(toApprove.Id, employee.Id));
    }
}
