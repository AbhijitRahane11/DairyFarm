
namespace DairyFarm.Application.DTOs.MilkCollections;

public class CollectorMilkCollectionResponse
{
    public int MilkCollectionId { get; set; }

    // Daily display number (1, 2, 3...)
    public int DailyEntryNumber { get; set; }

    // Farmer information
    public int FarmerId { get; set; }

    public string FarmerCode { get; set; } = string.Empty;

    public string FarmerName { get; set; } = string.Empty;

    public string? MobileNumber { get; set; }

    // Collection information
    public string Shift { get; set; } = string.Empty;

    public DateOnly CollectionDate { get; set; }

    public decimal Liters { get; set; }

    // Milk quality readings
    public decimal FatPercent { get; set; }

    public decimal SNFPercent { get; set; }

    public decimal? CLR { get; set; }

    public decimal? MilkDensityGPerMl { get; set; }

    public decimal? ProteinPercent { get; set; }

    public decimal? LactosePercent { get; set; }

    public decimal? AddedWaterPercent { get; set; }

    public decimal? MilkTemperatureCelsius { get; set; }

    // Entry information
    public DateTime CollectedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    // Editing information
    public DateTime? CollectorEditExpiresAtUtc { get; set; }

    public bool CanEdit { get; set; }
}
