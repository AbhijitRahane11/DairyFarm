namespace DairyFarm.Domain.Entities;

public class Person
{
    public int PersonId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? MobileNumber { get; set; }

    public string? EmailAddress { get; set; }

    public DateTime? MobileVerifiedAtUtc { get; set; }

    public DateTime? EmailVerifiedAtUtc { get; set; }

    public string? Address { get; set; }

    public string? ProfilePhotoUrl { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}