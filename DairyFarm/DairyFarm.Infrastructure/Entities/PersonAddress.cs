using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class PersonAddress
{
    public int PersonAddressId { get; set; }

    public int PersonId { get; set; }

    public string AddressType { get; set; } = null!;

    public string? RecipientName { get; set; }

    public string? MobileNumber { get; set; }

    public string AddressLine1 { get; set; } = null!;

    public string? AddressLine2 { get; set; }

    public string? Landmark { get; set; }

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string CountryCode { get; set; } = null!;

    public bool IsDefault { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public virtual Person Person { get; set; } = null!;
}
