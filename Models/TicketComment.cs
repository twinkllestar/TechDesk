namespace TechDesk.Models;

public class TicketComment
{
    public int CommentId { get; set; }

    public int TicketId { get; set; }

    public int EmployeeId { get; set; }

    public required string Content { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Ticket Ticket { get; set; } = null!;

    public Employee Employee { get; set; } = null!;
}
