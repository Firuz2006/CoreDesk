using System.Security.Claims;
using CoreDesk.Server.Data;
using CoreDesk.Server.Services;
using CoreDesk.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreDesk.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notificationService;

    public NotificationsController(ApplicationDbContext db, INotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<NotificationDto>>> GetMyNotifications()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var notifications = await _db.Notifications
            .Where(n => n.IsGlobal || n.TargetEmployeeId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                CreatedAt = n.CreatedAt,
                IsGlobal = n.IsGlobal
            })
            .ToListAsync();

        return Ok(notifications);
    }

    [HttpPost("broadcast")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Broadcast([FromBody] CreateNotificationRequest request)
    {
        await _notificationService.BroadcastAsync(request.Title, request.Message);
        return NoContent();
    }
}
