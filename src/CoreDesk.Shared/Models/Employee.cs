using Microsoft.AspNetCore.Identity;

namespace CoreDesk.Shared.Models;

public class Employee : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public ICollection<Employee> DirectReports { get; set; } = [];
    public DateOnly HireDate { get; set; }
    public ICollection<Asset> Assets { get; set; } = [];
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = [];
}
