using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class AppUserRole
{
    public int AppUserId { get; set; }

    public int RoleId { get; set; }

    public int? AssignedByAppUserId { get; set; }

    public DateTime AssignedAtUtc { get; set; }

    public virtual AppUser AppUser { get; set; } = null!;

    public virtual AppUser? AssignedByAppUser { get; set; }

    public virtual Role Role { get; set; } = null!;
}
