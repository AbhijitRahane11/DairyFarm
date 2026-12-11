using System.ComponentModel.DataAnnotations;

namespace DairyFarm.Application.DTOs.MilkCollections;

public class AdminMilkCollectionReportRequest
{
    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? Shift { get; set; }

    [Range(1, int.MaxValue)]
    public int? CollectorId { get; set; }

    [Range(1, int.MaxValue)]
    public int? FarmerId { get; set; }

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, int.MaxValue)]
    public int? PageSize { get; set; }
}