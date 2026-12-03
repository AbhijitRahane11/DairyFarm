
namespace DairyFarm.Application.Configuration;

public class BootstrapAdminSettings
{
    public const string SectionName = "AdminBootstrap";

    public string Secret { get; set; } = string.Empty;
}
