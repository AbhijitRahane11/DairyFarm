using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class AppUser
{
    public int AppUserId { get; set; }

    public int PersonId { get; set; }

    public string PasswordHash { get; set; } = null!;

    public Guid SecurityStamp { get; set; }

    public bool IsActive { get; set; }

    public bool MustChangePassword { get; set; }

    public int FailedLoginCount { get; set; }

    public DateTime? LockedUntilUtc { get; set; }

    public DateTime? LastLoginAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public virtual ICollection<AppUserRole> AppUserRoleAppUsers { get; set; } = new List<AppUserRole>();

    public virtual ICollection<AppUserRole> AppUserRoleAssignedByAppUsers { get; set; } = new List<AppUserRole>();

    public virtual ICollection<DeviceRegistration> DeviceRegistrations { get; set; } = new List<DeviceRegistration>();

    public virtual ICollection<Farmer> Farmers { get; set; } = new List<Farmer>();

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<UserSession> UserSessions { get; set; } = new List<UserSession>();
}
