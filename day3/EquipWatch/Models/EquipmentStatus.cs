namespace EquipWatch.Models;

public enum EquipmentStatus
{
    Running,
    Warning,
    Stopped,
    UnderMaintenance
}

public static class EquipmentStatusExtensions
{
    public static string ToDisplayString(this EquipmentStatus status) => status switch
    {
        EquipmentStatus.Running => "Running",
        EquipmentStatus.Warning => "Warning",
        EquipmentStatus.Stopped => "Stopped",
        EquipmentStatus.UnderMaintenance => "Under Maintenance",
        _ => status.ToString()
    };

    public static bool TryParseStatus(string? input, out EquipmentStatus status)
    {
        status = default;
        if (string.IsNullOrWhiteSpace(input)) return false;

        string normalized = input.Trim().Replace(" ", string.Empty);
        return Enum.TryParse(normalized, ignoreCase: true, out status)
               && Enum.IsDefined(typeof(EquipmentStatus), status);
    }
}