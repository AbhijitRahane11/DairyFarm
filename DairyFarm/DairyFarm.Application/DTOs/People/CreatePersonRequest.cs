using System.ComponentModel.DataAnnotations;

namespace DairyFarm.Application.DTOs.People;

public class CreatePersonRequest
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid mobile number.")]
    [StringLength(20)]
    public string? MobileNumber { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [StringLength(254)]
    public string? EmailAddress { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [Url(ErrorMessage = "Invalid profile photo URL.")]
    [StringLength(500)]
    public string? ProfilePhotoUrl { get; set; }
}