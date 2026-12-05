
using System.ComponentModel.DataAnnotations;

namespace DairyFarm.Application.DTOs.Authentication;

public class CreateUserAccountRequest
{
    [Range(1, int.MaxValue)]
    public int PersonId { get; set; }

    [Required]
    [MinLength(12)]
    [MaxLength(128)]
    public string InitialPassword { get; set; } = string.Empty;

    [Required]
    public string RoleName { get; set; } = string.Empty;
}
