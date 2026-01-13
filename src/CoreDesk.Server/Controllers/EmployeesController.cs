using System.Security.Claims;
using CoreDesk.Server.Data;
using CoreDesk.Shared.DTOs;
using CoreDesk.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreDesk.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<Employee> _userManager;

    public EmployeesController(ApplicationDbContext db, UserManager<Employee> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<List<EmployeeDto>>> GetAll()
    {
        var employees = await _db.Users
            .Include(e => e.Manager)
            .OrderBy(e => e.FullName)
            .ToListAsync();

        var result = new List<EmployeeDto>();
        foreach (var e in employees)
        {
            var roles = await _userManager.GetRolesAsync(e);
            result.Add(new EmployeeDto
            {
                Id = e.Id,
                Email = e.Email!,
                FullName = e.FullName,
                Department = e.Department,
                ManagerId = e.ManagerId,
                ManagerName = e.Manager?.FullName,
                HireDate = e.HireDate,
                Roles = roles.ToList()
            });
        }

        return Ok(result);
    }

    [HttpGet("team")]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult<List<EmployeeDto>>> GetTeam()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var employees = await _db.Users
            .Where(e => e.ManagerId == userId)
            .OrderBy(e => e.FullName)
            .ToListAsync();

        var result = new List<EmployeeDto>();
        foreach (var e in employees)
        {
            var roles = await _userManager.GetRolesAsync(e);
            result.Add(new EmployeeDto
            {
                Id = e.Id,
                Email = e.Email!,
                FullName = e.FullName,
                Department = e.Department,
                HireDate = e.HireDate,
                Roles = roles.ToList()
            });
        }

        return Ok(result);
    }

    [HttpGet("managers")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<List<EmployeeDto>>> GetManagers()
    {
        var managerRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Manager");
        var adminRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");

        if (managerRole == null && adminRole == null)
            return Ok(new List<EmployeeDto>());

        var roleIds = new List<string>();
        if (managerRole != null) roleIds.Add(managerRole.Id);
        if (adminRole != null) roleIds.Add(adminRole.Id);

        var managerUserIds = await _db.UserRoles
            .Where(ur => roleIds.Contains(ur.RoleId))
            .Select(ur => ur.UserId)
            .Distinct()
            .ToListAsync();

        var managers = await _db.Users
            .Where(u => managerUserIds.Contains(u.Id))
            .OrderBy(u => u.FullName)
            .Select(u => new EmployeeDto
            {
                Id = u.Id,
                Email = u.Email!,
                FullName = u.FullName,
                Department = u.Department
            })
            .ToListAsync();

        return Ok(managers);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Update(string id, [FromBody] UpdateEmployeeRequest request)
    {
        var employee = await _db.Users.FindAsync(id);
        if (employee == null)
            return NotFound();

        employee.Department = request.Department;
        employee.ManagerId = request.ManagerId;

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
