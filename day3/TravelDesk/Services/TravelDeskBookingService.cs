using System.Globalization;
using TravelDesk.Contracts;
using TravelDesk.Models;

namespace TravelDesk.Services;

public class TravelDeskBookingService
{
    private const int MinNights = 1;
    private const int MaxNights = 30;
    private const decimal MaxAmountInr = 100_000m;

    private readonly List<BookingHistoryEntry> _history = [];

    public IReadOnlyList<BookingHistoryEntry> History => _history.AsReadOnly();

    public bool TryCreateValidatedRequest(
        string? employeeId,
        string? hotelCode,
        string? checkInDateText,
        string? nightsText,
        string? roomType,
        string? amountText,
        out BookingRequest? request,
        out string validationError)
    {
        request = null;

        if (string.IsNullOrWhiteSpace(employeeId))
        {
            validationError = "Employee ID is required.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(hotelCode))
        {
            validationError = "Hotel code is required.";
            return false;
        }

        if (!DateOnly.TryParseExact(
                checkInDateText?.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly checkInDate))
        {
            validationError = "Invalid check-in date. Use a valid calendar date in yyyy-MM-dd format (e.g., 2027-01-15).";
            return false;
        }

        if (!int.TryParse(nightsText?.Trim(), out int nights) || nights < MinNights || nights > MaxNights)
        {
            validationError = $"Number of nights must be a whole number between {MinNights} and {MaxNights}.";
            return false;
        }

        string normalizedRoomType = roomType?.Trim() ?? string.Empty;
        if (normalizedRoomType.Equals("Standard", StringComparison.OrdinalIgnoreCase))
        {
            normalizedRoomType = "Standard";
        }
        else if (normalizedRoomType.Equals("Deluxe", StringComparison.OrdinalIgnoreCase))
        {
            normalizedRoomType = "Deluxe";
        }
        else
        {
            validationError = "Invalid room type. Supported values are 'Standard' and 'Deluxe'.";
            return false;
        }

        if (!decimal.TryParse(amountText?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount)
            || amount <= 0m
            || amount > MaxAmountInr)
        {
            validationError = $"Total amount must be greater than 0 and at most {MaxAmountInr:N2} INR.";
            return false;
        }

        if (decimal.Round(amount, 2) != amount)
        {
            validationError = "Total amount must have at most two decimal places.";
            return false;
        }

        request = new BookingRequest(
            employeeId.Trim().ToUpperInvariant(),
            hotelCode.Trim().ToUpperInvariant(),
            checkInDate,
            nights,
            normalizedRoomType,
            amount);

        validationError = string.Empty;
        return true;
    }

    public BookingResponse ProcessBooking(IHotelBookingProvider provider, BookingRequest request)
    {
        // Common workflow: calls any provider through the single application contract
        BookingResponse response = provider.BookHotel(request);

        if (response.IsSuccess)
        {
            _history.Add(new BookingHistoryEntry(
                provider.ProviderName,
                request,
                response,
                DateTime.Now));
        }

        return response;
    }
}