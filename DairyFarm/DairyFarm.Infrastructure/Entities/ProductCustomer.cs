using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class ProductCustomer
{
    public int ProductCustomerId { get; set; }

    public int PersonId { get; set; }

    public string CustomerCode { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime RegisteredAtUtc { get; set; }

    public virtual Person Person { get; set; } = null!;
}
