using EquipWatch.Contracts;
using EquipWatch.Models;
using EquipWatch.Observers;
using EquipWatch.Publishers;

namespace EquipWatch;

internal class Program
{
    private static void Main()
    {
        // Initialize sample equipment
        var equipmentMap = new Dictionary<string, Equipment>(StringComparer.OrdinalIgnoreCase)
        {
            ["EQ101"] = new Equipment("EQ101", "Hydraulic Press", EquipmentStatus.Running),
            ["EQ102"] = new Equipment("EQ102", "Packaging Conveyor", EquipmentStatus.Running)
        };

        // Initialize observers
        var maintenance = new MaintenanceTeamObserver();
        var dashboard = new ProductionDashboardObserver();
        var audit = new AuditDepartmentObserver();
        var safety = new SafetyComplianceObserver(); // 4th extensible observer

        var availableObservers = new Dictionary<string, IEquipmentObserver>
        {
            ["1"] = maintenance,
            ["2"] = dashboard,
            ["3"] = audit,
            ["4"] = safety
        };

        // Initial subscriptions per acceptance test setup:
        // EQ101 -> Maintenance, Dashboard, Audit
        // EQ102 -> Dashboard only
        equipmentMap["EQ101"].Subscribe(maintenance);
        equipmentMap["EQ101"].Subscribe(dashboard);
        equipmentMap["EQ101"].Subscribe(audit);
        equipmentMap["EQ102"].Subscribe(dashboard);

        bool running = true;
        while (running)
        {
            PrintMenu();
            Console.Write("Select an option (1-8): ");
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    DisplayEquipmentStatuses(equipmentMap);
                    break;
                case "2":
                    HandleSubscription(equipmentMap, availableObservers, subscribe: true);
                    break;
                case "3":
                    HandleSubscription(equipmentMap, availableObservers, subscribe: false);
                    break;
                case "4":
                    HandleStatusChange(equipmentMap);
                    break;
                case "5":
                    DisplaySubscriptions(equipmentMap);
                    break;
                case "6":
                    DisplayAuditHistory(audit);
                    break;
                case "7":
                    DemonstrateFailureHandling(equipmentMap["EQ101"], dashboard);
                    break;
                case "8":
                    running = false;
                    Console.WriteLine("Exiting EquipWatch. Goodbye.");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please enter a number between 1 and 8.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("  EquipWatch Equipment Status Monitoring");
        Console.WriteLine("==========================================");
        Console.WriteLine("1. Display equipment statuses");
        Console.WriteLine("2. Subscribe an observer to equipment");
        Console.WriteLine("3. Unsubscribe an observer");
        Console.WriteLine("4. Change equipment status");
        Console.WriteLine("5. Display subscriptions");
        Console.WriteLine("6. Display audit history");
        Console.WriteLine("7. Demonstrate observer failure handling");
        Console.WriteLine("8. Exit");
        Console.WriteLine("==========================================");
    }

    private static void DisplayEquipmentStatuses(Dictionary<string, Equipment> equipmentMap)
    {
        Console.WriteLine("--- Current Equipment Statuses ---");
        foreach (Equipment eq in equipmentMap.Values)
        {
            Console.WriteLine($"{eq.Id} | {eq.Name,-20} | Status: {eq.Status.ToDisplayString()}");
        }
    }

    private static void HandleSubscription(
        Dictionary<string, Equipment> equipmentMap,
        Dictionary<string, IEquipmentObserver> availableObservers,
        bool subscribe)
    {
        Equipment? equipment = PromptEquipment(equipmentMap);
        if (equipment is null) return;

        Console.WriteLine("Available Observers:");
        foreach (var (key, obs) in availableObservers)
        {
            Console.WriteLine($"  {key}. {obs.Name}");
        }

        Console.Write("Select observer number: ");
        string? obsKey = Console.ReadLine()?.Trim();

        if (obsKey is null || !availableObservers.TryGetValue(obsKey, out IEquipmentObserver? observer))
        {
            Console.WriteLine("Invalid observer selection.");
            return;
        }

        if (subscribe)
        {
            bool added = equipment.Subscribe(observer);
            Console.WriteLine(added
                ? $"Subscribed '{observer.Name}' to {equipment.Id} ({equipment.Name})."
                : $"'{observer.Name}' is already subscribed to {equipment.Id}. Duplicate prevented.");
        }
        else
        {
            bool removed = equipment.Unsubscribe(observer);
            Console.WriteLine(removed
                ? $"Unsubscribed '{observer.Name}' from {equipment.Id} ({equipment.Name})."
                : $"'{observer.Name}' is not currently subscribed to {equipment.Id}. No changes made.");
        }
    }

    private static void HandleStatusChange(Dictionary<string, Equipment> equipmentMap)
    {
        Equipment? equipment = PromptEquipment(equipmentMap);
        if (equipment is null) return;

        Console.WriteLine($"Current status of {equipment.Id}: {equipment.Status.ToDisplayString()}");
        Console.WriteLine("Supported statuses: Running, Warning, Stopped, Under Maintenance");
        Console.Write("Enter new status: ");
        string? rawStatus = Console.ReadLine();

        if (!EquipmentStatusExtensions.TryParseStatus(rawStatus, out EquipmentStatus newStatus))
        {
            Console.WriteLine("Invalid status value. Supported values: Running, Warning, Stopped, Under Maintenance.");
            return;
        }

        if (!equipment.ChangeStatus(newStatus))
        {
            Console.WriteLine($"{equipment.Id} is already in '{newStatus.ToDisplayString()}' status. No notification published.");
        }
    }

    private static void DisplaySubscriptions(Dictionary<string, Equipment> equipmentMap)
    {
        Console.WriteLine("--- Active Subscriptions ---");
        foreach (Equipment eq in equipmentMap.Values)
        {
            string subscribers = eq.Subscribers.Count > 0
                ? string.Join(", ", eq.Subscribers.Select(s => s.Name))
                : "(None)";
            Console.WriteLine($"{eq.Id} ({eq.Name}): {subscribers}");
        }
    }

    private static void DisplayAuditHistory(AuditDepartmentObserver audit)
    {
        Console.WriteLine("--- Audit Department History ---");
        if (audit.AuditHistory.Count == 0)
        {
            Console.WriteLine("No status changes recorded yet.");
            return;
        }

        for (int i = 0; i < audit.AuditHistory.Count; i++)
        {
            var entry = audit.AuditHistory[i];
            Console.WriteLine(
                $"{i + 1}. [{entry.Timestamp:yyyy-MM-dd HH:mm:ss}] {entry.EquipmentId} ({entry.EquipmentName}): " +
                $"{entry.PreviousStatus.ToDisplayString()} -> {entry.NewStatus.ToDisplayString()}");
        }
    }

    private static void DemonstrateFailureHandling(Equipment eq101, IEquipmentObserver workingObserver)
    {
        Console.WriteLine("--- Observer Failure Isolation Demo (O08) ---");
        var failingObserver = new FailingTestObserver();

        eq101.Subscribe(failingObserver);
        eq101.Subscribe(workingObserver);

        // Pick a target status guaranteed to differ from current status so notification fires
        EquipmentStatus targetStatus = eq101.Status == EquipmentStatus.Running
            ? EquipmentStatus.Warning
            : EquipmentStatus.Running;

        Console.WriteLine($"Subscribed '{failingObserver.Name}' and ensured '{workingObserver.Name}' is subscribed to {eq101.Id}.");
        Console.WriteLine($"Changing {eq101.Id} status to '{targetStatus.ToDisplayString()}'...");

        eq101.ChangeStatus(targetStatus);

        Console.WriteLine($"Verified {eq101.Id} preserved new status: {eq101.Status.ToDisplayString()}");

        // Clean up the test observer after the demo
        eq101.Unsubscribe(failingObserver);
        Console.WriteLine($"Cleaned up '{failingObserver.Name}' from {eq101.Id}.");
    }

    private static Equipment? PromptEquipment(Dictionary<string, Equipment> equipmentMap)
    {
        Console.Write("Enter Equipment ID (e.g., EQ101, EQ102): ");
        string? id = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(id) || !equipmentMap.TryGetValue(id, out Equipment? equipment))
        {
            Console.WriteLine($"Unknown equipment ID '{id}'. Valid IDs: {string.Join(", ", equipmentMap.Keys)}.");
            return null;
        }

        return equipment;
    }
}