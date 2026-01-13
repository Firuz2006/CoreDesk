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
[Route("api/[controller]")]
[Authorize]
public class AssetsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notificationService;

    public AssetsController(ApplicationDbContext db, INotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<List<AssetDto>>> GetAll()
    {
        var assets = await _db.Assets
            .Include(a => a.AssignedTo)
            .OrderBy(a => a.Name)
            .Select(a => new AssetDto
            {
                Id = a.Id,
                Name = a.Name,
                SerialNumber = a.SerialNumber,
                Type = a.Type,
                Status = a.Status,
                AssignedToId = a.AssignedToId,
                AssignedToName = a.AssignedTo != null ? a.AssignedTo.FullName : null,
                AssignedDate = a.AssignedDate
            })
            .ToListAsync();

        return Ok(assets);
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<AssetDto>>> GetMyAssets()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var assets = await _db.Assets
            .Where(a => a.AssignedToId == userId)
            .Select(a => new AssetDto
            {
                Id = a.Id,
                Name = a.Name,
                SerialNumber = a.SerialNumber,
                Type = a.Type,
                Status = a.Status,
                AssignedDate = a.AssignedDate
            })
            .ToListAsync();

        return Ok(assets);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<AssetDto>> Create([FromBody] CreateAssetRequest request)
    {
        var asset = new Asset
        {
            Name = request.Name,
            SerialNumber = request.SerialNumber,
            Type = request.Type,
            Status = AssetStatus.Available
        };

        _db.Assets.Add(asset);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new AssetDto
        {
            Id = asset.Id,
            Name = asset.Name,
            SerialNumber = asset.SerialNumber,
            Type = asset.Type,
            Status = asset.Status
        });
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Update(int id, [FromBody] AssetDto dto)
    {
        var asset = await _db.Assets.FindAsync(id);
        if (asset == null)
            return NotFound();

        asset.Name = dto.Name;
        asset.SerialNumber = dto.SerialNumber;
        asset.Type = dto.Type;
        asset.Status = dto.Status;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/assign")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Assign(int id, [FromBody] AssignAssetRequest request)
    {
        var asset = await _db.Assets.FindAsync(id);
        if (asset == null)
            return NotFound();

        var employee = await _db.Users.FindAsync(request.EmployeeId);
        if (employee == null)
            return BadRequest("Employee not found");

        asset.AssignedToId = request.EmployeeId;
        asset.AssignedDate = DateTime.UtcNow;
        asset.Status = AssetStatus.Assigned;

        await _db.SaveChangesAsync();

        await _notificationService.NotifyUserAsync(
            request.EmployeeId,
            "Asset Assigned",
            $"You have been assigned: {asset.Name} ({asset.SerialNumber})"
        );

        return NoContent();
    }

    [HttpPost("{id}/unassign")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Unassign(int id)
    {
        var asset = await _db.Assets.FindAsync(id);
        if (asset == null)
            return NotFound();

        var previousAssignee = asset.AssignedToId;

        asset.AssignedToId = null;
        asset.AssignedDate = null;
        asset.Status = AssetStatus.Available;

        await _db.SaveChangesAsync();

        if (previousAssignee != null)
        {
            await _notificationService.NotifyUserAsync(
                previousAssignee,
                "Asset Unassigned",
                $"Asset has been unassigned: {asset.Name} ({asset.SerialNumber})"
            );
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Delete(int id)
    {
        var asset = await _db.Assets.FindAsync(id);
        if (asset == null)
            return NotFound();

        _db.Assets.Remove(asset);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
