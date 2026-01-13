using CoreDesk.Shared.Enums;
using CoreDesk.Shared.Models;
using Microsoft.AspNetCore.Identity;

namespace CoreDesk.Server.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<Employee>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var db = services.GetRequiredService<ApplicationDbContext>();

        // Create roles
        string[] roles = ["Admin", "Manager", "Employee"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Create Admin
        var admin = await userManager.FindByEmailAsync("admin@test.com");
        if (admin == null)
        {
            admin = new Employee
            {
                UserName = "admin@test.com",
                Email = "admin@test.com",
                FullName = "Admin User",
                Department = "IT",
                HireDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-3)),
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Test123!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Create Manager
        var manager = await userManager.FindByEmailAsync("manager@test.com");
        if (manager == null)
        {
            manager = new Employee
            {
                UserName = "manager@test.com",
                Email = "manager@test.com",
                FullName = "Manager User",
                Department = "Engineering",
                HireDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-2)),
                EmailConfirmed = true
            };
            await userManager.CreateAsync(manager, "Test123!");
            await userManager.AddToRoleAsync(manager, "Manager");
        }

        // Create Employee
        var employee = await userManager.FindByEmailAsync("employee@test.com");
        if (employee == null)
        {
            employee = new Employee
            {
                UserName = "employee@test.com",
                Email = "employee@test.com",
                FullName = "Employee User",
                Department = "Engineering",
                ManagerId = manager.Id,
                HireDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-1)),
                EmailConfirmed = true
            };
            await userManager.CreateAsync(employee, "Test123!");
            await userManager.AddToRoleAsync(employee, "Employee");
        }

        // Seed Assets
        if (!db.Assets.Any())
        {
            db.Assets.AddRange(
                new Asset
                {
                    Name = "Dell XPS 15",
                    SerialNumber = "DXP-001",
                    Type = AssetType.Laptop,
                    Status = AssetStatus.Available
                },
                new Asset
                {
                    Name = "MacBook Pro 14",
                    SerialNumber = "MBP-001",
                    Type = AssetType.Laptop,
                    Status = AssetStatus.Assigned,
                    AssignedToId = employee.Id,
                    AssignedDate = DateTime.UtcNow.AddDays(-30)
                },
                new Asset
                {
                    Name = "LG 27\" 4K Monitor",
                    SerialNumber = "LG27-001",
                    Type = AssetType.Monitor,
                    Status = AssetStatus.Available
                },
                new Asset
                {
                    Name = "Dell 24\" Monitor",
                    SerialNumber = "D24-001",
                    Type = AssetType.Monitor,
                    Status = AssetStatus.Assigned,
                    AssignedToId = employee.Id,
                    AssignedDate = DateTime.UtcNow.AddDays(-30)
                },
                new Asset
                {
                    Name = "iPhone 14 Pro",
                    SerialNumber = "IP14-001",
                    Type = AssetType.Phone,
                    Status = AssetStatus.Available
                },
                new Asset
                {
                    Name = "Samsung Galaxy S23",
                    SerialNumber = "SGS23-001",
                    Type = AssetType.Phone,
                    Status = AssetStatus.Retired
                },
                new Asset
                {
                    Name = "Logitech MX Keys",
                    SerialNumber = "LMX-001",
                    Type = AssetType.Other,
                    Status = AssetStatus.Available
                },
                new Asset
                {
                    Name = "Logitech MX Master 3",
                    SerialNumber = "LMM3-001",
                    Type = AssetType.Other,
                    Status = AssetStatus.Available
                }
            );
            await db.SaveChangesAsync();
        }

        // Seed Leave Requests
        if (!db.LeaveRequests.Any())
        {
            var currentYear = DateTime.Today.Year;
            db.LeaveRequests.AddRange(
                new LeaveRequest
                {
                    EmployeeId = employee.Id,
                    StartDate = new DateOnly(currentYear, 2, 10),
                    EndDate = new DateOnly(currentYear, 2, 14),
                    Type = LeaveType.Vacation,
                    Status = LeaveStatus.Approved,
                    ReviewedById = manager.Id,
                    ReviewedAt = DateTime.UtcNow.AddDays(-60)
                },
                new LeaveRequest
                {
                    EmployeeId = employee.Id,
                    StartDate = new DateOnly(currentYear, 3, 5),
                    EndDate = new DateOnly(currentYear, 3, 6),
                    Type = LeaveType.Sick,
                    Status = LeaveStatus.Approved,
                    ReviewedById = manager.Id,
                    ReviewedAt = DateTime.UtcNow.AddDays(-45)
                },
                new LeaveRequest
                {
                    EmployeeId = employee.Id,
                    StartDate = new DateOnly(currentYear, 4, 1),
                    EndDate = new DateOnly(currentYear, 4, 1),
                    Type = LeaveType.Personal,
                    Status = LeaveStatus.Rejected,
                    ReviewedById = manager.Id,
                    ReviewedAt = DateTime.UtcNow.AddDays(-30)
                },
                new LeaveRequest
                {
                    EmployeeId = employee.Id,
                    StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14)),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(18)),
                    Type = LeaveType.Vacation,
                    Status = LeaveStatus.Pending
                }
            );
            await db.SaveChangesAsync();
        }

        // Seed welcome notification
        if (!db.Notifications.Any())
        {
            db.Notifications.Add(new Notification
            {
                Title = "Welcome to CoreDesk",
                Message = "Welcome to the Enterprise Resource Hub! Check out your dashboard for assets and leave information.",
                IsGlobal = true,
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            });
            await db.SaveChangesAsync();
        }
    }
}
