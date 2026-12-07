using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DairyFarm.Application.DTOs.Farmers;

public class CreateFarmerRequest
{

    [Range(1,int.MaxValue)]
    public int PersonId { get; set; }
    [Required]
    [RegularExpression("^(Morning|Evening$", ErrorMessage = "Shift must be Morning or Evening.")]
    public string Shift { get; set; } = string.Empty;
}
