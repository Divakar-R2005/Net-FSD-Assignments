using System.Globalization;
using TravelDesk.Contracts;
using TravelDesk.Legacy;
using TravelDesk.Models;

namespace TravelDesk.Adapters;

public sealed class LegacyHotelBookingAdapter : IHotelBookingProvider
{
    private readonly LegacyHotelBookingSystem _legacySystem;

    public string ProviderName => "Legacy Provider (via Adapter)";

    public LegacyHotelBookingAdapter(LegacyHotelBookingSystem legacySystem)
    {
        _legacySystem = legacySystem;
    }

    public BookingResponse BookHotel(BookingRequest request)
    {
        DateOnly checkOutDate = request.CheckInDate.AddDays(request.Nights);

        string legacyRoomClass = request.RoomType.ToUpperInvariant() switch
        {
            "STANDARD" => "STD",
            "DELUXE" => "DLX",
            _ => "UNK"
        };

        int chargeInPaise = decimal.ToInt32(
            decimal.Round(request.TotalAmountInr * 100m, 0, MidpointRounding.AwayFromZero));

        var legacyRequest = new LegacyBookingRequest
        {
            CustomerReference = request.EmployeeId,
            PropertyReference = request.HotelCode.ToUpperInvariant(),
            ArrivalDate = request.CheckInDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
            DepartureDate = checkOutDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
            RoomClass = legacyRoomClass,
            ChargeInPaise = chargeInPaise
        };

        LegacyBookingResponse legacyResponse = _legacySystem.SubmitReservation(legacyRequest);

        return NormalizeResponse(legacyResponse, request.HotelCode.ToUpperInvariant());
    }

    private static BookingResponse NormalizeResponse(LegacyBookingResponse legacyResponse, string hotelCode)
    {
        decimal normalizedAmountInr = legacyResponse.ChargedAmountInPaise / 100m;

        return legacyResponse.ResultCode switch
        {
            0 => new BookingResponse(
                IsSuccess: true,
                ReservationReference: legacyResponse.ConfirmationNumber,
                TotalAmountInr: normalizedAmountInr,
                Message: $"Booking confirmed at {hotelCode} via Legacy Provider."),

            1 => new BookingResponse(
                IsSuccess: false,
                ReservationReference: null,
                TotalAmountInr: 0m,
                Message: $"Hotel {hotelCode} is unavailable at Legacy Provider."),

            2 => new BookingResponse(
                IsSuccess: false,
                ReservationReference: null,
                TotalAmountInr: 0m,
                Message: $"Legacy Provider rejected the request as invalid (check hotel code '{hotelCode}' or room class)."),

            _ => new BookingResponse(
                IsSuccess: false,
                ReservationReference: null,
                TotalAmountInr: 0m,
                Message: $"Unexpected Legacy Provider result code: {legacyResponse.ResultCode}.")
        };
    }
}