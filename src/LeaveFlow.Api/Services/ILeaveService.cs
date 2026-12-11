using LeaveFlow.Api.DTOs;

namespace LeaveFlow.Api.Services;

public interface ILeaveService
{
    Task<IReadOnlyList<LeaveRequestResponse>> GetMyLeavesAsync(int employeeId, int page, int pageSize);
    Task<IReadOnlyList<LeaveRequestResponse>> GetPendingForReviewerAsync(int reviewerId, bool isAdmin, int page, int pageSize);
    Task<LeaveRequestResponse> SubmitLeaveAsync(int employeeId, CreateLeaveRequestDto dto);
    Task<LeaveRequestResponse> DecideLeaveAsync(int leaveId, int reviewerId, bool isAdmin, LeaveDecisionDto dto);
    Task CancelLeaveAsync(int leaveId, int employeeId);
}
