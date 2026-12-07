
namespace DairyFarm.Infrastructure.Entities;

public partial class FarmerCollectorAssignment
{
    public int AssignmentId { get; set; }

    public int FarmerId { get; set; }

    public int CollectorId { get; set; }

    public string Shift { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime AssignedAtUtc { get; set; }

    public int AssignedByAppUserId { get; set; }

    // Navigation properties
    public virtual Farmer Farmer { get; set; } = null!;

    public virtual Collector Collector { get; set; } = null!;

    public virtual AppUser AssignedByAppUser { get; set; } = null!;
}
