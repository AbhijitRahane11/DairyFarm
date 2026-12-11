namespace DairyFarm.Application.DTOs.MilkCollections;

public class AdminMilkCollectionReportResponse
{
    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public long TotalRecords { get; set; }

    public int TotalPages { get; set; }

    public decimal TotalLiters { get; set; }

    public IReadOnlyList<MilkCollectionHistoryResponse> Items { get; set; } = Array.Empty<MilkCollectionHistoryResponse>();

    public IReadOnlyList<AdminCollectorMilkCollectionSummaryResponse> CollectorSummaries { get; set; } = Array.Empty<AdminCollectorMilkCollectionSummaryResponse>();
}