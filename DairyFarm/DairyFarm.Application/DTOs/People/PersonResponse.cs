namespace DairyFarm.Application.DTOs.People;

public class PersonResponse
{
    public int PersonId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? MobileNumber { get; set; }

    public string? EmailAddress { get; set; }

    public string? Address { get; set; }

    public string? ProfilePhotoUrl { get; set; }

    public bool IsMobileVerified { get; set; }

    public bool IsEmailVerified { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}