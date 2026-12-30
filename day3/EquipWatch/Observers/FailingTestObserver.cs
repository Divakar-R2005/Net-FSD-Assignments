using EquipWatch.Contracts;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class FailingTestObserver : IEquipmentObserver
{
    public string Name => "Failing Test Observer";

    public void OnStatusChanged(EquipmentStatusChangedEvent statusEvent)
    {
        throw new InvalidOperationException(
            $"Simulated notification failure while processing {statusEvent.EquipmentId}.");
    }
}