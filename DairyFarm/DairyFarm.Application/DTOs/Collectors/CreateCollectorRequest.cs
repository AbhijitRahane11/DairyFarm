
using System.ComponentModel.DataAnnotations;

namespace DairyFarm.Application.DTOs.Collectors;

public class CreateCollectorRequest
{
    [Range(1, int.MaxValue)]
    public int PersonId { get; set; }
}
