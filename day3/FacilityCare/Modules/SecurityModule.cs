using FacilityCare.Configuration;

namespace FacilityCare.Modules;

public class SecurityModule
{
    public FacilityConfiguration GetConfiguration() => FacilityConfiguration.Instance;

    public void DisplayStatus()
    {
        var config = GetConfiguration();
        Console.WriteLine("--- Security Status ---");
        Console.WriteLine($"Facility Name           : {config.FacilityName}");
        Console.WriteLine($"Security Desk Extension : {config.SecurityDeskExtension}");
        Console.WriteLine($"Maintenance Mode        : {(config.IsMaintenanceMode ? "Enabled" : "Disabled")}");
    }
}