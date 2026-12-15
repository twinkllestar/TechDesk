namespace TechDesk.Models;

public enum TicketCategory
{
    Hardware,
    Software,
    Network,
    Access,
    Other
}

public enum TicketPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum TicketStatus
{
    Open,
    InProgress,
    OnHold,
    Resolved,
    Closed
}

public class Ticket
{
    public int TicketId { get; set; }

    public required string Title { get; set; }

    public required string Description { get; set; }

    public TicketCategory Category { get; set; }

    public TicketPriority Priority { get; set; } = TicketPriority.Medium;

    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DueAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public int EmployeeId { get; set; }

    public int? AssetId { get; set; }

    public int? AssignedTechnicianId { get; set; }

    public Employee Employee { get; set; } = null!;

    public Asset? Asset { get; set; }

    public Employee? AssignedTechnician { get; set; }

    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
}
