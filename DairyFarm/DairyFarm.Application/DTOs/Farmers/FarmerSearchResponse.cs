
namespace DairyFarm.Application.DTOs.Farmers;

public class FarmerSearchResponse
{
    public int FarmerId { get; set; }

    public int PersonId { get; set; }

    public string FarmerCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? MobileNumber { get; set; }

    public string? EmailAddress { get; set; }

    public bool IsActive { get; set; }
}
