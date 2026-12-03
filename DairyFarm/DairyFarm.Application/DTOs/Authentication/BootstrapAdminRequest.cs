
using System.ComponentModel.DataAnnotations;

namespace DairyFarm.Application.DTOs.Authentication;

public class BootstrapAdminRequest
{
    [Range(1, int.MaxValue)]
    public int PersonId { get; set; }

    [Required]
    [MinLength(12, ErrorMessage = "Password must contain at least 12 characters.")]
    public string InitialPassword { get; set; } = string.Empty;
}
