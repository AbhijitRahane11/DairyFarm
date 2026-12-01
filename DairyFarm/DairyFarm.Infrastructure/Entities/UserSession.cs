using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class UserSession
{
    public long UserSessionId { get; set; }

    public int AppUserId { get; set; }

    public byte[] RefreshTokenHash { get; set; } = null!;

    public string? DeviceName { get; set; }

    public string? Platform { get; set; }

    public string? Ipaddress { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime LastHeartbeatAtUtc { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    public virtual AppUser AppUser { get; set; } = null!;
}
