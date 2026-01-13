namespace CoreDesk.Shared.DTOs;

public class EmployeeDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? ManagerId { get; set; }
    public string? ManagerName { get; set; }
    public DateOnly HireDate { get; set; }
    public List<string> Roles { get; set; } = [];
}

public class UpdateEmployeeRequest
{
    public string? Department { get; set; }
    public string? ManagerId { get; set; }
}
