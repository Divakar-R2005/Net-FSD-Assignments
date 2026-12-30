using EquipWatch.Contracts;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class MaintenanceTeamObserver : IEquipmentObserver
{
    public string Name => "Maintenance Team";

    public void OnStatusChanged(EquipmentStatusChangedEvent statusEvent)
    {
        // Alert ONLY for Warning or Stopped
        if (statusEvent.NewStatus is EquipmentStatus.Warning or EquipmentStatus.Stopped)
        {
            Console.WriteLine(
                $"  [Maintenance Alert] {statusEvent.Timestamp:HH:mm:ss} | " +
                $"{statusEvent.EquipmentId} ({statusEvent.EquipmentName}): " +
                $"{statusEvent.PreviousStatus.ToDisplayString()} -> {statusEvent.NewStatus.ToDisplayString()} — Dispatching technician.");
        }
    }
}