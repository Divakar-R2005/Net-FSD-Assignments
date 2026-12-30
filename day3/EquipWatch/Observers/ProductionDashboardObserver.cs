using EquipWatch.Contracts;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class ProductionDashboardObserver : IEquipmentObserver
{
    public string Name => "Production Dashboard";

    public void OnStatusChanged(EquipmentStatusChangedEvent statusEvent)
    {
        Console.WriteLine(
            $"  [Production Dashboard] {statusEvent.Timestamp:HH:mm:ss} | " +
            $"{statusEvent.EquipmentId} ({statusEvent.EquipmentName}) updated: " +
            $"{statusEvent.PreviousStatus.ToDisplayString()} -> {statusEvent.NewStatus.ToDisplayString()}");
    }
}