using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class Person
{
    public int PersonId { get; set; }

    public string FullName { get; set; } = null!;

    public string? MobileNumber { get; set; }

    public string? EmailAddress { get; set; }

    public DateTime? MobileVerifiedAtUtc { get; set; }

    public DateTime? EmailVerifiedAtUtc { get; set; }

    public string? Address { get; set; }

    public string? ProfilePhotoUrl { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public virtual AppUser? AppUser { get; set; }

    public virtual Collector? Collector { get; set; }

    public virtual ICollection<ContactVerificationChallenge> ContactVerificationChallenges { get; set; } = new List<ContactVerificationChallenge>();

    public virtual Farmer? Farmer { get; set; }

    public virtual ICollection<PersonAddress> PersonAddresses { get; set; } = new List<PersonAddress>();

    public virtual ProductCustomer? ProductCustomer { get; set; }
}
