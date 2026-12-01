using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class DeviceRegistration
{
    public int DeviceRegistrationId { get; set; }

    public int AppUserId { get; set; }

    public string Platform { get; set; } = null!;

    public string? DeviceName { get; set; }

    public string PushToken { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime RegisteredAtUtc { get; set; }

    public DateTime? LastSeenAtUtc { get; set; }

    public virtual AppUser AppUser { get; set; } = null!;
}
