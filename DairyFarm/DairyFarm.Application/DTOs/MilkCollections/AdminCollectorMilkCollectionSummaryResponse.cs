namespace DairyFarm.Application.DTOs.MilkCollections;

public class AdminCollectorMilkCollectionSummaryResponse
{
    public int CollectorId { get; set; }

    public string CollectorCode { get; set; } = string.Empty;

    public string CollectorName { get; set; } = string.Empty;

    public long TotalEntries { get; set; }

    public decimal TotalLiters { get; set; }
}