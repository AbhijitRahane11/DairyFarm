
namespace DairyFarm.Infrastructure.Entities;

public partial class MilkCollection
{
    public int MilkCollectionId { get; set; }

    public int FarmerId { get; set; }

    public int CollectorId { get; set; }

    public string Shift { get; set; } = string.Empty;

    public DateOnly CollectionDate { get; set; }

    // Milk quantity
    public decimal Liters { get; set; }

    // Milk quality parameters
    public decimal FatPercent { get; set; }

    public decimal SNFPercent { get; set; }

    public decimal? CLR { get; set; }

    public decimal? MilkDensityGPerMl { get; set; }

    public decimal? ProteinPercent { get; set; }

    public decimal? LactosePercent { get; set; }

    public decimal? AddedWaterPercent { get; set; }

    public decimal? MilkTemperatureCelsius { get; set; }

    // Collection information
    public DateTime CollectedAtUtc { get; set; }

    public int CreatedByAppUserId { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    // Collector editing configuration captured at creation
    public int? CollectorEditWindowMinutesAtCreation { get; set; }

    public DateTime? CollectorEditExpiresAtUtc { get; set; }

    public int? UpdatedByAppUserId { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    // Navigation properties
    public virtual Farmer Farmer { get; set; } = null!;

    public virtual Collector Collector { get; set; } = null!;

    public virtual AppUser CreatedByAppUser { get; set; } = null!;

    public virtual AppUser? UpdatedByAppUser { get; set; }
}
