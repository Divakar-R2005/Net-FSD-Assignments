using System.Diagnostics;
using System.Runtime.CompilerServices;
using FacilityCare.Configuration;
using FacilityCare.Modules;

namespace FacilityCare;

internal class Program
{
    private static async Task Main(string[] args)
    {
        // Fresh-process entry point for S07 (runs before any module touches the Singleton)
        if (args.Contains("--test-concurrency", StringComparer.OrdinalIgnoreCase))
        {
            await RunFreshConcurrentInitializationTestAsync();
            return;
        }

        var visitorModule = new VisitorManagementModule();
        var maintenanceModule = new MaintenanceModule();
        var securityModule = new SecurityModule();

        bool running = true;
        while (running)
        {
            PrintMenu();
            Console.Write("Select an option (1-7): ");
            string? input = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    Console.WriteLine(FacilityConfiguration.Instance.GetConfigurationSummary());
                    break;

                case "2":
                    HandleCapacityUpdate(maintenanceModule);
                    break;

                case "3":
                    HandleMaintenanceModeToggle(maintenanceModule);
                    break;

                case "4":
                    visitorModule.DisplayStatus();
                    break;

                case "5":
                    securityModule.DisplayStatus();
                    break;

                case "6":
                    await VerifySharedIdentityAsync(visitorModule, maintenanceModule, securityModule);
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Exiting FacilityCare. Goodbye.");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please enter a number between 1 and 7.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("  FacilityCare Configuration Management");
        Console.WriteLine("==========================================");
        Console.WriteLine("1. Display facility configuration");
        Console.WriteLine("2. Change maximum visitor capacity");
        Console.WriteLine("3. Enable or disable maintenance mode");
        Console.WriteLine("4. Display visitor management status");
        Console.WriteLine("5. Display security status");
        Console.WriteLine("6. Verify shared instance identity & concurrency");
        Console.WriteLine("7. Exit");
        Console.WriteLine("==========================================");
    }

    private static void HandleCapacityUpdate(MaintenanceModule maintenanceModule)
    {
        Console.Write($"Enter new maximum visitor capacity ({FacilityConfiguration.MinVisitorCapacity}-{FacilityConfiguration.MaxVisitorCapacity}): ");
        string? raw = Console.ReadLine()?.Trim();

        if (!int.TryParse(raw, out int newCapacity))
        {
            Console.WriteLine("Invalid input. Please enter a whole number.");
            return;
        }

        maintenanceModule.UpdateVisitorCapacity(newCapacity);
    }

    private static void HandleMaintenanceModeToggle(MaintenanceModule maintenanceModule)
    {
        maintenanceModule.DisplayStatus();
        Console.Write("Enable maintenance mode? (Y to enable / N to disable): ");
        string? choice = Console.ReadLine()?.Trim().ToUpperInvariant();

        if (choice == "Y")
        {
            maintenanceModule.UpdateMaintenanceMode(true);
        }
        else if (choice == "N")
        {
            maintenanceModule.UpdateMaintenanceMode(false);
        }
        else
        {
            Console.WriteLine("Invalid input. Enter 'Y' to enable or 'N' to disable. No changes made.");
        }
    }

    private static async Task VerifySharedIdentityAsync(
        VisitorManagementModule visitor,
        MaintenanceModule maintenance,
        SecurityModule security)
    {
        Console.WriteLine("--- 1. Cross-Module Object Identity Check ---");
        var vConfig = visitor.GetConfiguration();
        var mConfig = maintenance.GetConfiguration();
        var sConfig = security.GetConfiguration();

        Console.WriteLine($"Visitor Module Hash     : {RuntimeHelpers.GetHashCode(vConfig)}");
        Console.WriteLine($"Maintenance Module Hash : {RuntimeHelpers.GetHashCode(mConfig)}");
        Console.WriteLine($"Security Module Hash    : {RuntimeHelpers.GetHashCode(sConfig)}");

        bool sameVM = ReferenceEquals(vConfig, mConfig);
        bool sameMS = ReferenceEquals(mConfig, sConfig);
        Console.WriteLine($"ReferenceEquals(Visitor, Maintenance) : {sameVM}");
        Console.WriteLine($"ReferenceEquals(Maintenance, Security): {sameMS}");
        Console.WriteLine($"Total Constructor Invocations         : {FacilityConfiguration.CreationCount}");

        Console.WriteLine();
        Console.WriteLine("--- 2. Fresh-Process Concurrent Initialization Test (20 Tasks) ---");

        // Launch a fresh child process so the Singleton is guaranteed uninitialized
        string? exePath = Environment.ProcessPath;
        if (!string.IsNullOrEmpty(exePath))
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = "--test-concurrency",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process is not null)
            {
                string output = await process.StandardOutput.ReadToEndAsync();
                await process.WaitForExitAsync();
                Console.Write(output);
                return;
            }
        }

        // Fallback if child process launch is restricted
        await RunFreshConcurrentInitializationTestAsync();
    }

    private static async Task RunFreshConcurrentInitializationTestAsync()
    {
        const int taskCount = 20;
        using var startGate = new ManualResetEventSlim(false);
        var tasks = new Task<FacilityConfiguration>[taskCount];

        for (int i = 0; i < taskCount; i++)
        {
            tasks[i] = Task.Run(() =>
            {
                startGate.Wait(); // Hold all 20 threads until released simultaneously
                return FacilityConfiguration.Instance;
            });
        }

        // Release all 20 threads at once against an uninitialized Singleton
        startGate.Set();
        FacilityConfiguration[] instances = await Task.WhenAll(tasks);

        FacilityConfiguration baseline = instances[0];
        bool allIdentical = instances.All(inst => ReferenceEquals(baseline, inst));
        int uniqueHashCount = instances.Select(RuntimeHelpers.GetHashCode).Distinct().Count();

        Console.WriteLine($"Concurrent Tasks Executed     : {taskCount}");
        Console.WriteLine($"Unique Object Instances       : {uniqueHashCount}");
        Console.WriteLine($"Constructor Invocations       : {FacilityConfiguration.CreationCount}");
        Console.WriteLine($"All 20 ReferenceEquals Match  : {allIdentical}");
        Console.WriteLine($"Shared Identity Hash          : {RuntimeHelpers.GetHashCode(baseline)}");
    }
}