using EquipWatch.Contracts;
using EquipWatch.Models;

namespace EquipWatch.Publishers;

public class Equipment
{
    private readonly List<IEquipmentObserver> _observers = [];

    public string Id { get; }
    public string Name { get; }
    public EquipmentStatus Status { get; private set; }

    public IReadOnlyList<IEquipmentObserver> Subscribers => _observers.AsReadOnly();

    public Equipment(string id, string name, EquipmentStatus initialStatus = EquipmentStatus.Running)
    {
        Id = id;
        Name = name;
        Status = initialStatus;
    }

    public bool Subscribe(IEquipmentObserver observer)
    {
        if (_observers.Contains(observer))
        {
            return false; // Prevent duplicate registration
        }

        _observers.Add(observer);
        return true;
    }

    public bool Unsubscribe(IEquipmentObserver observer)
    {
        return _observers.Remove(observer);
    }

    public bool ChangeStatus(EquipmentStatus newStatus)
    {
        if (Status == newStatus)
        {
            return false; // No change — do not notify
        }

        EquipmentStatus previousStatus = Status;
        Status = newStatus; // Preserve new status even if an observer fails

        var statusEvent = new EquipmentStatusChangedEvent(
            Id,
            Name,
            previousStatus,
            newStatus,
            DateTime.Now);

        NotifyObservers(statusEvent);
        return true;
    }

    private void NotifyObservers(EquipmentStatusChangedEvent statusEvent)
    {
        // Snapshot the list so modifications during notification cannot break iteration
        foreach (IEquipmentObserver observer in _observers.ToArray())
        {
            try
            {
                observer.OnStatusChanged(statusEvent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [ERROR] Observer '{observer.Name}' failed during notification: {ex.Message}");
            }
        }
    }
}