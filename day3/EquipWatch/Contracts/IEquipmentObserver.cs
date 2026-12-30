using EquipWatch.Models;

namespace EquipWatch.Contracts;

public interface IEquipmentObserver
{
    string Name { get; }
    void OnStatusChanged(EquipmentStatusChangedEvent statusEvent);
}