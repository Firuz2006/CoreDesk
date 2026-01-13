using System.Security.Claims;
using CoreDesk.Server.Data;
using CoreDesk.Server.Services;
using CoreDesk.Shared.DTOs;
using CoreDesk.Shared.Enums;
using CoreDesk.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreDesk.Server.Controllers;

[ApiController]
[Route("api/leave")]
[Authorize]
public class LeaveRequestsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ILeaveService _leaveService;

    public LeaveRequestsController(ApplicationDbContext db, ILeaveService leaveService)
    {
        _db = db;
        _leaveService = leaveService;
    }

    [HttpGet]
    public async Task<ActionResult<List<LeaveRequestDto>>> GetMyRequests()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var requests = await _db.LeaveRequests
            .Where(l => l.EmployeeId == userId)
            .OrderByDescending(l => l.StartDate)
            .Select(l => new LeaveRequestDto
            {
                Id = l.Id,
                EmployeeId = l.EmployeeId,
                EmployeeName = l.Employee.FullName,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                Type = l.Type,
                Status = l.Status,
                ReviewedAt = l.ReviewedAt
            })
            .ToListAsync();

        return Ok(requests);
    }

    [HttpGet("balance")]
    public async Task<ActionResult<LeaveBalanceDto>> GetBalance()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var balance = await _leaveService.GetBalanceAsync(userId!, DateTime.Today.Year);
        return Ok(balance);
    }

    [HttpPost]
    public async Task<ActionResult<LeaveRequestDto>> Create([FromBody] CreateLeaveRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = userId!,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Type = request.Type,
            Status = LeaveStatus.Pending
        };

        _db.LeaveRequests.Add(leaveRequest);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMyRequests), new LeaveRequestDto
        {
            Id = leaveRequest.Id,
            EmployeeId = leaveRequest.EmployeeId,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Type = leaveRequest.Type,
            Status = leaveRequest.Status
        });
    }

    [HttpGet("pending")]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult<List<LeaveRequestDto>>> GetPendingForManager()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Get direct reports' pending requests
        var requests = await _db.LeaveRequests
            .Include(l => l.Employee)
            .Where(l => l.Employee.ManagerId == userId && l.Status == LeaveStatus.Pending)
            .OrderBy(l => l.StartDate)
            .Select(l => new LeaveRequestDto
            {
                Id = l.Id,
                EmployeeId = l.EmployeeId,
                EmployeeName = l.Employee.FullName,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                Type = l.Type,
                Status = l.Status
            })
            .ToListAsync();

        return Ok(requests);
    }

    [HttpGet("team")]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult<List<LeaveRequestDto>>> GetTeamLeaves([FromQuery] int? year, [FromQuery] int? month)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var targetYear = year ?? DateTime.Today.Year;
        var targetMonth = month ?? DateTime.Today.Month;

        var startOfMonth = new DateOnly(targetYear, targetMonth, 1);
        var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

        var requests = await _db.LeaveRequests
            .Include(l => l.Employee)
            .Where(l => l.Employee.ManagerId == userId
                        && l.Status == LeaveStatus.Approved
                        && l.StartDate <= endOfMonth
                        && l.EndDate >= startOfMonth)
            .OrderBy(l => l.StartDate)
            .Select(l => new LeaveRequestDto
            {
                Id = l.Id,
                EmployeeId = l.EmployeeId,
                EmployeeName = l.Employee.FullName,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                Type = l.Type,
                Status = l.Status
            })
            .ToListAsync();

        return Ok(requests);
    }

    [HttpPost("{id}/approve")]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult> Approve(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Verify the request is from a direct report
        var request = await _db.LeaveRequests
            .Include(l => l.Employee)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (request == null)
            return NotFound();

        if (request.Employee.ManagerId != userId && !User.IsInRole("Admin"))
            return Forbid();

        await _leaveService.ApproveAsync(id, userId!);
        return NoContent();
    }

    [HttpPost("{id}/reject")]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult> Reject(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var request = await _db.LeaveRequests
            .Include(l => l.Employee)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (request == null)
            return NotFound();

        if (request.Employee.ManagerId != userId && !User.IsInRole("Admin"))
            return Forbid();

        await _leaveService.RejectAsync(id, userId!);
        return NoContent();
    }
}
