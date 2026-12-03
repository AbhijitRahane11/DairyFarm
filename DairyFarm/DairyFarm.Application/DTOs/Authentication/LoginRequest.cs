using System.ComponentModel.DataAnnotations;

namespace DairyFarm.Application.DTOs.Authentication;

public class LoginRequest
{
    [Required(ErrorMessage = "Mobile number or email is required.")]
    [StringLength(254)]
    public string LoginIdentifier { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}