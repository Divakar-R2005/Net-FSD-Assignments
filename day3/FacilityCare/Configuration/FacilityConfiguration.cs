using System.Runtime.CompilerServices;

namespace FacilityCare.Configuration;

public sealed class FacilityConfiguration
{
    public const int MinVisitorCapacity = 1;
    public const int MaxVisitorCapacity = 500;

    private static int _creationCount;

    // Thread-safe, lazy initialization guaranteed by the CLR
    private static readonly Lazy<FacilityConfiguration> _instance =
        new(() => new FacilityConfiguration(), LazyThreadSafetyMode.ExecutionAndPublication);

    private readonly Lock _stateLock = new();

    public string FacilityName { get; }
    public int SecurityDeskExtension { get; }
    public int MaxVisitorCapacitySetting { get; private set; }
    public bool IsMaintenanceMode { get; private set; }

    public static int CreationCount => Volatile.Read(ref _creationCount);

    // Private constructor prevents external instantiation
    private FacilityConfiguration()
    {
        Interlocked.Increment(ref _creationCount);
        FacilityName = "Harmony Business Park";
        MaxVisitorCapacitySetting = 150;
        IsMaintenanceMode = false;
        SecurityDeskExtension = 101;
    }

    public static FacilityConfiguration Instance => _instance.Value;

    public bool TryUpdateMaxVisitorCapacity(int newCapacity, out string message)
    {
        if (newCapacity < MinVisitorCapacity || newCapacity > MaxVisitorCapacity)
        {
            message = $"Invalid capacity ({newCapacity}). Value must be between {MinVisitorCapacity} and {MaxVisitorCapacity}. Existing capacity ({MaxVisitorCapacitySetting}) unchanged.";
            return false;
        }

        lock (_stateLock)
        {
            MaxVisitorCapacitySetting = newCapacity;
        }

        message = $"Maximum visitor capacity updated to {newCapacity}.";
        return true;
    }

    public void SetMaintenanceMode(bool enabled)
    {
        lock (_stateLock)
        {
            IsMaintenanceMode = enabled;
        }
    }

    public string GetConfigurationSummary()
    {
        lock (_stateLock)
        {
            return $"""
                    --- Facility Configuration ---
                    Facility Name           : {FacilityName}
                    Maximum Visitor Capacity: {MaxVisitorCapacitySetting}
                    Maintenance Mode        : {(IsMaintenanceMode ? "Enabled" : "Disabled")}
                    Security Desk Extension : {SecurityDeskExtension}
                    Instance Identity Hash  : {RuntimeHelpers.GetHashCode(this)}
                    """;
        }
    }
}