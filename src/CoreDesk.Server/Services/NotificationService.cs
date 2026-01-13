using CoreDesk.Server.Data;
using CoreDesk.Server.Hubs;
using CoreDesk.Shared.Models;
using Microsoft.AspNetCore.SignalR;

namespace CoreDesk.Server.Services;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _db;
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(ApplicationDbContext db, IHubContext<NotificationHub> hubContext)
    {
        _db = db;
        _hubContext = hubContext;
    }

    public async Task NotifyUserAsync(string userId, string title, string message)
    {
        // Persist to DB
        _db.Notifications.Add(new Notification
        {
            Title = title,
            Message = message,
            TargetEmployeeId = userId,
            IsGlobal = false,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        // Push via SignalR
        await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", title, message);
    }

    public async Task BroadcastAsync(string title, string message)
    {
        _db.Notifications.Add(new Notification
        {
            Title = title,
            Message = message,
            IsGlobal = true,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync("ReceiveNotification", title, message);
    }
}
