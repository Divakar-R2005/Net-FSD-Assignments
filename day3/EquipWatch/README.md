# EquipWatch — Industrial Equipment Status Monitoring

**Assignment 02:** Observer Design Pattern (Behavioral)  
**Technology:** C#, .NET 10 Console Application  

---

## 1. Overview & Problem Statement

### The Original Approach & Coupling Problems
In the previous EquipWatch implementation, the equipment monitoring module directly invoked concrete methods on the Maintenance, Production Dashboard, and Audit modules whenever a machine changed state. This tight coupling caused several issues:
- **Rigid extensibility:** Adding any new notification consumer required modifying the core monitoring logic (violating the Open/Closed Principle).
- **Direct concrete dependencies:** The publisher depended on specific department classes rather than an abstraction.
- **No runtime flexibility:** Teams could not subscribe or unsubscribe dynamically while the application was running.
- **Cascading failures:** An unhandled exception in one consumer could interrupt notifications to all remaining consumers.

### How the Observer Pattern Resolves It
The **Observer design pattern** defines a one-to-many dependency between a publisher (`Equipment`) and any number of observers implementing `IEquipmentObserver`. When an equipment's status changes, it notifies all currently subscribed observers through the interface without knowing their concrete types. Teams can subscribe or unsubscribe at runtime per machine, and each observer reacts independently.

---

## 2. Project Structure

```text
EquipWatch/
├── EquipWatch.csproj
├── Program.cs
├── Models/
│   ├── EquipmentStatus.cs
│   └── EquipmentStatusChangedEvent.cs
├── Contracts/
│   └── IEquipmentObserver.cs
├── Publishers/
│   └── Equipment.cs
├── Observers/
│   ├── MaintenanceTeamObserver.cs
│   ├── ProductionDashboardObserver.cs
│   ├── AuditDepartmentObserver.cs
│   ├── SafetyComplianceObserver.cs
│   └── FailingTestObserver.cs
└── README.md
```

---

## 3. Prerequisites & Execution Steps

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/) (`dotnet --version` should report `10.x`)
- Visual Studio 2026 or VS Code

### Running the Application
1. Open a terminal in the `EquipWatch` project directory.
2. Build and run the console application:

   ```bash
   dotnet run
   ```

3. On startup, the application initializes:
   - **EQ101 (Hydraulic Press):** `Running` — subscribed by Maintenance Team, Production Dashboard, and Audit Department.
   - **EQ102 (Packaging Conveyor):** `Running` — subscribed by Production Dashboard only.
4. Use menu options `1`–`8` to view statuses, manage subscriptions, trigger status changes, inspect audit history, and run the observer failure isolation demo.

---

## 4. Design Decisions & Extensibility

- **Abstraction-Based Contract:** `Equipment` depends solely on `IEquipmentObserver` (`OnStatusChanged(EquipmentStatusChangedEvent)`), never on concrete department classes.
- **Duplicate & Redundant Event Prevention:** `Equipment.Subscribe` ignores already-registered observers, and `Equipment.ChangeStatus` skips notification when the new status matches the current status.
- **Failure Isolation:** `Equipment.NotifyObservers` iterates over a snapshot of subscribers and wraps each notification in a `try/catch` block. A failing observer logs an error without blocking other observers or reverting the machine's new status.
- **Extensibility Without Modifying Publisher (O10):** `SafetyComplianceObserver` was added as a fourth observer simply by implementing `IEquipmentObserver` and registering it in `Program.cs`. Zero changes were required in `Equipment.cs`.

---

## 5. Acceptance Test Summary

| ID | Action | Expected Behavior | Status |
|---|---|---|---|
| **O01** | Change `EQ101` from `Running` to `Warning` | Maintenance alert, dashboard update, and one audit record | Pass |
| **O02** | Set `EQ101` to `Warning` again | No new notification or audit entry | Pass |
| **O03** | Unsubscribe Maintenance from `EQ101` | Subscription removed | Pass |
| **O04** | Change `EQ101` to `Stopped` | Dashboard and Audit receive event; Maintenance receives nothing | Pass |
| **O05** | Change `EQ102` to `Warning` | Only Production Dashboard receives event | Pass |
| **O06** | Subscribe Dashboard to `EQ102` twice | Duplicate prevented; one registration remains | Pass |
| **O07** | Change unknown equipment `EQ999` | Validation error displayed; no notification | Pass |
| **O08** | Subscribe failing observer & working observer to `EQ101`; change status | Failure logged; working observer receives event; new status preserved | Pass |
| **O09** | Unregister an observer that is not subscribed | Handled safely with a clear message | Pass |
| **O10** | Subscribe 4th observer (`SafetyComplianceObserver`) and change status | Receives event without any changes to `Equipment.cs` | Pass |