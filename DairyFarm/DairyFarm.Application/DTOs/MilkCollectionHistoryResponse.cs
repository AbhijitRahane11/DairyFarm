
namespace DairyFarm.Application.DTOs.MilkCollections;

public class MilkCollectionHistoryResponse
{
    public int MilkCollectionId { get; set; }

    public int FarmerId { get; set; }

    public string FarmerCode { get; set; } = string.Empty;

    public string FarmerName { get; set; } = string.Empty;

    public string CollectorCode { get; set; } = string.Empty;

    public string CollectorName { get; set; } = string.Empty;

    public string Shift { get; set; } = string.Empty;

    public DateOnly CollectionDate { get; set; }

    // Milk quantity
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

    // Collection timestamps
    public DateTime CollectedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
