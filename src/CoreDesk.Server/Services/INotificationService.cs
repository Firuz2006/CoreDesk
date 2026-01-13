namespace CoreDesk.Server.Services;

public interface INotificationService
{
    Task NotifyUserAsync(string userId, string title, string message);
    Task BroadcastAsync(string title, string message);
}
