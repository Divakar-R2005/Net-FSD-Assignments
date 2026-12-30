using EquipWatch.Contracts;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class AuditDepartmentObserver : IEquipmentObserver
{
    private readonly List<EquipmentStatusChangedEvent> _auditLog = [];

    public string Name => "Audit Department";
    public IReadOnlyList<EquipmentStatusChangedEvent> AuditHistory => _auditLog.AsReadOnly();

    public void OnStatusChanged(EquipmentStatusChangedEvent statusEvent)
    {
        _auditLog.Add(statusEvent);
        Console.WriteLine(
            $"  [Audit Department] Recorded entry #{_auditLog.Count} for {statusEvent.EquipmentId} " +
            $"({statusEvent.PreviousStatus.ToDisplayString()} -> {statusEvent.NewStatus.ToDisplayString()}).");
    }
}