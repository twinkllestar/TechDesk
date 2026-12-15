using Microsoft.EntityFrameworkCore;
using TechDesk.Models;

namespace TechDesk.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(TechDeskDbContext context)
    {
        // Demo data is added only to an empty employee table.
        if (await context.Employees.AnyAsync()) //AnyAsync() 会异步检查 Employees 表是否至少有一条记录。
        {
                                                // 有记录 → return，跳过 Seed
            return;
        }

        // Keep all three groups of seed records in one transaction.
        // 这三次 SaveChanges 都在同一个transaction里 
        await using var transaction = await context.Database.BeginTransactionAsync();

        var employees = new List<Employee>
        {
            new()
            {
                FirstName = "Jordan",
                LastName = "Lee",
                Email = "jordan.lee@example.com",
                Department = "Operations",
                Role = EmployeeRole.Employee
            },
            new()
            {
                FirstName = "Morgan",
                LastName = "Patel",
                Email = "morgan.patel@example.com",
                Department = "IT",
                Role = EmployeeRole.Technician
            },
            new()
            {
                FirstName = "Casey",
                LastName = "Reed",
                Email = "casey.reed@example.com",
                Department = "Finance",
                Role = EmployeeRole.Employee
            }
        };

        context.Employees.AddRange(employees); // add these employees EFCore change tracker, labled as added e the change tracker with the generated EmployeeId

        await context.SaveChangesAsync(); // save to database
        // EF core will update the EmployeeId in the employees list with the generated value from the database.
        var assets = new List<Asset>
        {
            new()
            {
                AssetTag = "TD-LAP-001",
                Name = "Operations Laptop",
                Type = AssetType.Laptop,
                SerialNumber = "SN-LAP-1001",
                Status = AssetStatus.Assigned,
                PurchaseDate = new DateTime(2025, 3, 15),
                AssignedEmployeeId = employees[0].EmployeeId // able to access the EmployeeId because it was updated after SaveChangesAsync
            },
            new()
            {
                AssetTag = "TD-MON-001",
                Name = "IT Support Monitor",
                Type = AssetType.Monitor,
                SerialNumber = "SN-MON-2001",
                Status = AssetStatus.Assigned,
                PurchaseDate = new DateTime(2025, 5, 10),
                AssignedEmployeeId = employees[1].EmployeeId
            },
            new()
            {
                AssetTag = "TD-PRN-001",
                Name = "Shared Office Printer",
                Type = AssetType.Printer,
                SerialNumber = "SN-PRN-3001",
                Status = AssetStatus.UnderMaintenance,
                PurchaseDate = new DateTime(2024, 8, 20)
            }
        };

        context.Assets.AddRange(assets);
        await context.SaveChangesAsync();

        var tickets = new List<Ticket>
        {
            new()
            {
                Title = "Laptop battery drains quickly",
                Description = "The laptop battery loses charge within an hour of normal use.",
                Category = TicketCategory.Hardware,
                Priority = TicketPriority.Medium,
                Status = TicketStatus.InProgress,
                EmployeeId = employees[0].EmployeeId,
                AssetId = assets[0].AssetId,
                AssignedTechnicianId = employees[1].EmployeeId
            },
            new()
            {
                Title = "Printer paper jam",
                Description = "The shared printer reports a paper jam and will not print.",
                Category = TicketCategory.Hardware,
                Priority = TicketPriority.High,
                Status = TicketStatus.Open,
                EmployeeId = employees[2].EmployeeId,
                AssetId = assets[2].AssetId
            },
            new()
            {
                Title = "Request access to finance folder",
                Description = "Please grant access to the shared monthly reporting folder.",
                Category = TicketCategory.Access,
                Priority = TicketPriority.Low,
                Status = TicketStatus.Open,
                EmployeeId = employees[2].EmployeeId,
                AssignedTechnicianId = employees[1].EmployeeId
            }
        };

        context.Tickets.AddRange(tickets);
        await context.SaveChangesAsync();

        // Make the seed data permanent only after every group has been saved.
        await transaction.CommitAsync();
    }
}
