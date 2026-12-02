using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DairyFarm.Application.DTOs.People;

public class UpdatePersonRequest
{
    [Required(ErrorMessage = "Full Name is Required")]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid Mobile Number")]
    [StringLength(20)]
    public string? MobileNumber { get; set; }

    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [StringLength(254)]
    public string? EmailAddress { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [Url(ErrorMessage = "Invalid Profile Photo Url")]
    [StringLength(500)]
    public string? ProfilePhotoUrl { get; set; }

}
