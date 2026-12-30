using EquipWatch.Contracts;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class SafetyComplianceObserver : IEquipmentObserver
{
    public string Name => "Safety Compliance";

    public void OnStatusChanged(EquipmentStatusChangedEvent statusEvent)
    {
        if (statusEvent.NewStatus is EquipmentStatus.Stopped or EquipmentStatus.UnderMaintenance)
        {
            Console.WriteLine(
                $"  [Safety Compliance] {statusEvent.Timestamp:HH:mm:ss} | " +
                $"Lockout/Tagout check triggered for {statusEvent.EquipmentId} ({statusEvent.EquipmentName}) " +
                $"[Status: {statusEvent.NewStatus.ToDisplayString()}].");
        }
        else
        {
            Console.WriteLine(
                $"  [Safety Compliance] {statusEvent.Timestamp:HH:mm:ss} | " +
                $"Cleared {statusEvent.EquipmentId} ({statusEvent.EquipmentName}) for {statusEvent.NewStatus.ToDisplayString()} operation.");
        }
    }
}