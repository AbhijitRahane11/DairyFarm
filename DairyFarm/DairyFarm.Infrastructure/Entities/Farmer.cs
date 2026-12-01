using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class Farmer
{
    public int FarmerId { get; set; }

    public int PersonId { get; set; }

    public string FarmerCode { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime JoinedAtUtc { get; set; }

    public int CreatedByAppUserId { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public virtual AppUser CreatedByAppUser { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
