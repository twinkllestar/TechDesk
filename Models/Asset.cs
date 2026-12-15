namespace TechDesk.Models;

public enum AssetType
{
    Laptop,
    Desktop,
    Monitor,
    Printer,
    Mobile,
    NetworkEquipment,
    Other
}

public enum AssetStatus
{
    Available,
    Assigned,
    UnderMaintenance,
    Retired
}

public class Asset
{
    public int AssetId { get; set; }

    public required string AssetTag { get; set; }

    public required string Name { get; set; }

    public AssetType Type { get; set; }

    public string? SerialNumber { get; set; }

    public AssetStatus Status { get; set; } = AssetStatus.Available;

    public DateTime? PurchaseDate { get; set; }

    public int? AssignedEmployeeId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Employee? AssignedEmployee { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
