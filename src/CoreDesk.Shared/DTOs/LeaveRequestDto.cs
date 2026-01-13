using CoreDesk.Shared.Enums;

namespace CoreDesk.Shared.DTOs;

public class LeaveRequestDto
{
    public int Id { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public LeaveType Type { get; set; }
    public LeaveStatus Status { get; set; }
    public string? ReviewedByName { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public int Days => EndDate.DayNumber - StartDate.DayNumber + 1;
}

public class CreateLeaveRequest
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public LeaveType Type { get; set; }
}

public class LeaveBalanceDto
{
    public int TotalDays { get; set; } = 20;
    public int UsedDays { get; set; }
    public int RemainingDays => TotalDays - UsedDays;
}
