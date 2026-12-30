# FacilityCare — Centralized Facility Configuration Management

**Assignment 01:** Singleton Design Pattern (Creational)  
**Technology:** C#, .NET 10 Console Application  

---

## 1. Overview & Problem Statement

### The Original Problem
In the existing FacilityCare application, each operational module (`VisitorManagement`, `Maintenance`, and `Security`) instantiates its own configuration object. This causes:
- **State divergence:** Enabling maintenance mode in one module does not update the others.
- **Duplicate data:** Multiple objects hold identical copies of facility settings in memory.
- **Concurrency risks:** Simultaneous startup requests can unintentionally create multiple configuration instances.

### How Singleton Resolves It
The **Singleton design pattern** ensures that `FacilityConfiguration` has **only one instance** per running application process and provides a single global access point (`FacilityConfiguration.Instance`). All three modules read from and write to the exact same object in memory, guaranteeing immediate consistency.

### Why Singleton Belongs to the Creational Category
Creational design patterns abstract and control *how objects are instantiated*. Singleton specifically governs object creation by preventing external classes from instantiating it directly and restricting the class to a single shared instance.

---

## 2. Project Structure

```text
FacilityCare/
├── FacilityCare.csproj
├── Program.cs
├── Configuration/
│   └── FacilityConfiguration.cs
├── Modules/
│   ├── VisitorManagementModule.cs
│   ├── MaintenanceModule.cs
│   └── SecurityModule.cs
└── README.md
```
## 3. Prerequisites & Execution Steps

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/) (`dotnet --version` should report `10.x`)
- Visual Studio 2026 or VS Code

### Running the Application
1. Open a terminal in the `FacilityCare` project directory.
2. Build and run the console application:

   ```bash
   dotnet run
   ```

3. Use the interactive menu (options `1`–`7`) to view configuration, update capacity/maintenance mode, check module statuses, and verify Singleton identity.

### Running the Fresh-Process Concurrency Test (S07)
Menu option `6` automatically spawns a fresh child process to test concurrent initialization before the Singleton is created. You can also run it directly from the command line:

```bash
dotnet run -- --test-concurrency
```

---

## 4. Design Decisions

- **Sealed Class & Private Constructor:** `FacilityConfiguration` is marked `sealed` with a `private` constructor to prevent external instantiation or subclassing.
- **Thread-Safe Lazy Initialization:** Uses `Lazy<FacilityConfiguration>` with `LazyThreadSafetyMode.ExecutionAndPublication` so concurrent first-access requests cannot create multiple instances.
- **Thread-Safe State Updates:** Uses .NET's `System.Threading.Lock` to synchronize reads and writes to mutable settings (`MaxVisitorCapacitySetting`, `IsMaintenanceMode`).
- **Input Validation:** Rejects visitor capacity values below `1` or above `500` without altering the existing value.
- **True Object Identity Verification:** Uses `Object.ReferenceEquals` and `RuntimeHelpers.GetHashCode` (alongside an atomic `CreationCount` counter) to prove reference identity rather than value equality.