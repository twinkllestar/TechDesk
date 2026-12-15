namespace TechDesk.Models;

public enum EmployeeRole
{
    Employee,
    Technician,
    Admin
}

public class Employee
{
    public int EmployeeId { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Email { get; set; }

    public string? Department { get; set; }

    public EmployeeRole Role { get; set; } = EmployeeRole.Employee;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Ticket> SubmittedTickets { get; set; } = new List<Ticket>();

    public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();

    public ICollection<TicketComment> TicketComments { get; set; } = new List<TicketComment>();
}
