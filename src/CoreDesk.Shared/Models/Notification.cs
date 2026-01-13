namespace CoreDesk.Shared.Models;

public class Notification
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsGlobal { get; set; }
    public string? TargetEmployeeId { get; set; }
}
