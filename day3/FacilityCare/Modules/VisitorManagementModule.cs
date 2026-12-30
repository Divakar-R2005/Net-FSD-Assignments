using FacilityCare.Configuration;

namespace FacilityCare.Modules;

public class VisitorManagementModule
{
    public FacilityConfiguration GetConfiguration() => FacilityConfiguration.Instance;

    public void DisplayStatus()
    {
        var config = GetConfiguration();
        string registrationStatus = config.IsMaintenanceMode
            ? "Unavailable (Maintenance Mode Active)"
            : "Available";

        Console.WriteLine("--- Visitor Management Status ---");
        Console.WriteLine($"Maximum Visitor Capacity : {config.MaxVisitorCapacitySetting}");
        Console.WriteLine($"New Visitor Registration : {registrationStatus}");
    }
}