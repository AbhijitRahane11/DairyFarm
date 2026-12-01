using System;
using System.Collections.Generic;

namespace DairyFarm.Infrastructure.Entities;

public partial class ContactVerificationChallenge
{
    public int ContactVerificationChallengeId { get; set; }

    public int PersonId { get; set; }

    public string ContactType { get; set; } = null!;

    public string ContactValue { get; set; } = null!;

    public string Otphash { get; set; } = null!;

    public string Purpose { get; set; } = null!;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? VerifiedAtUtc { get; set; }

    public int AttemptCount { get; set; }

    public int MaxAttempts { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual Person Person { get; set; } = null!;
}
