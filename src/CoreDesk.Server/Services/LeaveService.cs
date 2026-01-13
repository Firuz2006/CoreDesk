using CoreDesk.Server.Data;
using CoreDesk.Shared.DTOs;
using CoreDesk.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace CoreDesk.Server.Services;

public class LeaveService : ILeaveService
{
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notificationService;

    public LeaveService(ApplicationDbContext db, INotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;
    }

    public async Task<LeaveBalanceDto> GetBalanceAsync(string employeeId, int year)
    {
        var usedDays = await _db.LeaveRequests
            .Where(l => l.EmployeeId == employeeId
                        && l.Status == LeaveStatus.Approved
                        && l.Type == LeaveType.Vacation
                        && l.StartDate.Year == year)
            .Select(l => l.EndDate.DayNumber - l.StartDate.DayNumber + 1)
            .SumAsync();

        return new LeaveBalanceDto
        {
            TotalDays = 20,
            UsedDays = usedDays
        };
    }

    public async Task ApproveAsync(int requestId, string reviewerId)
    {
        var request = await _db.LeaveRequests
            .Include(l => l.Employee)
            .FirstOrDefaultAsync(l => l.Id == requestId);

        if (request == null || request.Status != LeaveStatus.Pending)
            return;

        request.Status = LeaveStatus.Approved;
        request.ReviewedById = reviewerId;
        request.ReviewedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await _notificationService.NotifyUserAsync(
            request.EmployeeId,
            "Leave Request Approved",
            $"Your {request.Type} leave request from {request.StartDate:MMM d} to {request.EndDate:MMM d} has been approved."
        );
    }

    public async Task RejectAsync(int requestId, string reviewerId)
    {
        var request = await _db.LeaveRequests
            .Include(l => l.Employee)
            .FirstOrDefaultAsync(l => l.Id == requestId);

        if (request == null || request.Status != LeaveStatus.Pending)
            return;

        request.Status = LeaveStatus.Rejected;
        request.ReviewedById = reviewerId;
        request.ReviewedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await _notificationService.NotifyUserAsync(
            request.EmployeeId,
            "Leave Request Rejected",
            $"Your {request.Type} leave request from {request.StartDate:MMM d} to {request.EndDate:MMM d} has been rejected."
        );
    }
}
