
namespace DairyFarm.Application.DTOs.Farmers;

public class AdminFarmerListResponse
{
    public int FarmerId { get; set; }

    public int PersonId { get; set; }

    public string FarmerCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? MobileNumber { get; set; }

    public string? EmailAddress { get; set; }

    public bool IsActive { get; set; }

    public List<FarmerAssignmentResponse> Assignments { get; set; } = [];
}

public class FarmerAssignmentResponse
{
    public int AssignmentId { get; set; }

    public int CollectorId { get; set; }

    public string CollectorCode { get; set; } = string.Empty;

    public string CollectorName { get; set; } = string.Empty;

    public string Shift { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime AssignedAtUtc { get; set; }
}
