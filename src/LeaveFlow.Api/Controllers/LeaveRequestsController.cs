using System.Security.Claims;
using LeaveFlow.Api.DTOs;
using LeaveFlow.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/leaves")]
public class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveService _leaveService;

    public LeaveRequestsController(ILeaveService leaveService)
    {
        _leaveService = leaveService;
    }

    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyList<LeaveRequestResponse>>> GetMyLeaves(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var result = await _leaveService.GetMyLeavesAsync(GetCurrentUserId(), page, pageSize);
        return Ok(result);
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IReadOnlyList<LeaveRequestResponse>>> GetPending(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var isAdmin = User.IsInRole("Admin");
        var result = await _leaveService.GetPendingForReviewerAsync(GetCurrentUserId(), isAdmin, page, pageSize);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LeaveRequestResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<LeaveRequestResponse>> Submit(CreateLeaveRequestDto dto)
    {
        var created = await _leaveService.SubmitLeaveAsync(GetCurrentUserId(), dto);
        return Created($"/api/leaves/{created.Id}", created);
    }

    [HttpPatch("{id:int}/decision")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<LeaveRequestResponse>> Decide(int id, LeaveDecisionDto dto)
    {
        var isAdmin = User.IsInRole("Admin");
        var updated = await _leaveService.DecideLeaveAsync(id, GetCurrentUserId(), isAdmin, dto);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancel(int id)
    {
        await _leaveService.CancelLeaveAsync(id, GetCurrentUserId());
        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Missing user identifier claim.");
        return int.Parse(raw);
    }
}
