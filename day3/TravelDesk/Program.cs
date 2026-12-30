using TravelDesk.Adapters;
using TravelDesk.Contracts;
using TravelDesk.Legacy;
using TravelDesk.Models;
using TravelDesk.Providers;
using TravelDesk.Services;

namespace TravelDesk;

internal class Program
{
    private static void Main()
    {
        IHotelBookingProvider internalProvider = new InternalHotelBookingProvider();
        IHotelBookingProvider legacyProvider = new LegacyHotelBookingAdapter(new LegacyHotelBookingSystem());
        var bookingService = new TravelDeskBookingService();

        bool running = true;
        while (running)
        {
            PrintMenu();
            Console.Write("Select an option (1-4): ");
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ExecuteBookingFlow(bookingService, internalProvider);
                    break;
                case "2":
                    ExecuteBookingFlow(bookingService, legacyProvider);
                    break;
                case "3":
                    DisplayHistory(bookingService);
                    break;
                case "4":
                    running = false;
                    Console.WriteLine("Exiting TravelDesk. Goodbye.");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please enter a number between 1 and 4.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("  TravelDesk Corporate Hotel Booking");
        Console.WriteLine("==========================================");
        Console.WriteLine("1. Book a hotel using the internal provider");
        Console.WriteLine("2. Book a hotel using the legacy provider");
        Console.WriteLine("3. Display booking history");
        Console.WriteLine("4. Exit");
        Console.WriteLine("==========================================");
    }

    private static void ExecuteBookingFlow(
        TravelDeskBookingService bookingService,
        IHotelBookingProvider provider)
    {
        Console.WriteLine($"--- New Booking ({provider.ProviderName}) ---");

        Console.Write("Employee ID (e.g., EMP1001): ");
        string? employeeId = Console.ReadLine();

        Console.Write("Hotel Code (e.g., H101, H102): ");
        string? hotelCode = Console.ReadLine();

        Console.Write("Check-in Date (yyyy-MM-dd, e.g., 2027-01-15): ");
        string? checkInDate = Console.ReadLine();

        Console.Write("Number of Nights (1-30): ");
        string? nights = Console.ReadLine();

        Console.Write("Room Type (Standard / Deluxe): ");
        string? roomType = Console.ReadLine();

        Console.Write("Total Amount in INR (e.g., 4500.50): ");
        string? amount = Console.ReadLine();

        if (!bookingService.TryCreateValidatedRequest(
                employeeId, hotelCode, checkInDate, nights, roomType, amount,
                out BookingRequest? request, out string validationError))
        {
            Console.WriteLine($"\n[Validation Error] {validationError}");
            Console.WriteLine("Provider was not called.");
            return;
        }

        BookingResponse response = bookingService.ProcessBooking(provider, request!);

        Console.WriteLine("\n--- Normalized Booking Result ---");
        Console.WriteLine($"Provider  : {provider.ProviderName}");
        Console.WriteLine($"Status    : {(response.IsSuccess ? "Success" : "Failed")}");
        Console.WriteLine($"Reference : {response.ReservationReference ?? "N/A"}");
        Console.WriteLine($"Total INR : {response.TotalAmountInr:F2}");
        Console.WriteLine($"Message   : {response.Message}");
    }

    private static void DisplayHistory(TravelDeskBookingService bookingService)
    {
        Console.WriteLine("--- Successful Booking History ---");
        if (bookingService.History.Count == 0)
        {
            Console.WriteLine("No successful bookings recorded yet.");
            return;
        }

        for (int i = 0; i < bookingService.History.Count; i++)
        {
            var entry = bookingService.History[i];
            Console.WriteLine(
                $"{i + 1}. [{entry.BookedAt:yyyy-MM-dd HH:mm:ss}] {entry.ProviderName} | " +
                $"Ref: {entry.Response.ReservationReference} | Emp: {entry.Request.EmployeeId} | " +
                $"Hotel: {entry.Request.HotelCode} | Check-in: {entry.Request.CheckInDate:yyyy-MM-dd} " +
                $"({entry.Request.Nights}n, {entry.Request.RoomType}) | INR {entry.Response.TotalAmountInr:F2}");
        }
    }
}