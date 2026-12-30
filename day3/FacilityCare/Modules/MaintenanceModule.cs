using FacilityCare.Configuration;

namespace FacilityCare.Modules;

public class MaintenanceModule
{
    public FacilityConfiguration GetConfiguration() => FacilityConfiguration.Instance;

    public void DisplayStatus()
    {
        var config = GetConfiguration();
        Console.WriteLine($"Current Maintenance Mode : {(config.IsMaintenanceMode ? "Enabled" : "Disabled")}");
    }

    public void UpdateVisitorCapacity(int newCapacity)
    {
        var config = GetConfiguration();
        config.TryUpdateMaxVisitorCapacity(newCapacity, out string message);
        Console.WriteLine(message);
    }

    public void UpdateMaintenanceMode(bool enable)
    {
        var config = GetConfiguration();
        config.SetMaintenanceMode(enable);
        Console.WriteLine($"Maintenance mode is now {(enable ? "Enabled" : "Disabled")}.");
    }
}