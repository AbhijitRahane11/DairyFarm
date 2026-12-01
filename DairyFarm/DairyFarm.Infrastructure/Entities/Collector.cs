using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class Collector
{
    public int CollectorId { get; set; }

    public int PersonId { get; set; }

    public string CollectorCode { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime JoinedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public virtual Person Person { get; set; } = null!;
}
