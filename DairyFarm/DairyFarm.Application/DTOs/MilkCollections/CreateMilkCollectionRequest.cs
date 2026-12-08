
using System.ComponentModel.DataAnnotations;

namespace DairyFarm.Application.DTOs.MilkCollections;

public class CreateMilkCollectionRequest
{
    // Farmer information
    [Range(1, int.MaxValue)]
    public int FarmerId { get; set; }

    // Collection shift
    [Required]
    [MaxLength(20)]
    public string Shift { get; set; } = string.Empty;

    // Milk quantity
    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal Liters { get; set; }

    // Required milk quality readings
    [Range(typeof(decimal), "0", "100")]
    public decimal FatPercent { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal SNFPercent { get; set; }

    // Optional milk quality readings
    [Range(typeof(decimal), "0", "9999.99")]
    public decimal? CLR { get; set; }

    [Range(typeof(decimal), "0.0001", "999.9999")]
    public decimal? MilkDensityGPerMl { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal? ProteinPercent { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal? LactosePercent { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal? AddedWaterPercent { get; set; }

    [Range(typeof(decimal), "-273.15", "999.99")]
    public decimal? MilkTemperatureCelsius { get; set; }
}
