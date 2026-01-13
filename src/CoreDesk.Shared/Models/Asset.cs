using CoreDesk.Shared.Enums;

namespace CoreDesk.Shared.Models;

public class Asset
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public AssetType Type { get; set; }
    public AssetStatus Status { get; set; }
    public string? AssignedToId { get; set; }
    public Employee? AssignedTo { get; set; }
    public DateTime? AssignedDate { get; set; }
}
