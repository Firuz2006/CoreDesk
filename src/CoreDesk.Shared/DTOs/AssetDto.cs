using CoreDesk.Shared.Enums;

namespace CoreDesk.Shared.DTOs;

public class AssetDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public AssetType Type { get; set; }
    public AssetStatus Status { get; set; }
    public string? AssignedToId { get; set; }
    public string? AssignedToName { get; set; }
    public DateTime? AssignedDate { get; set; }
}

public class CreateAssetRequest
{
    public string Name { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public AssetType Type { get; set; }
}

public class AssignAssetRequest
{
    public string EmployeeId { get; set; } = string.Empty;
}
