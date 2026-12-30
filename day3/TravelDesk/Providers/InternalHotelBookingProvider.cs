using TravelDesk.Contracts;
using TravelDesk.Models;

namespace TravelDesk.Providers;

public class InternalHotelBookingProvider : IHotelBookingProvider
{
    private int _sequence = 1000;

    public string ProviderName => "Internal Provider";

    public BookingResponse BookHotel(BookingRequest request)
    {
        string hotel = request.HotelCode.ToUpperInvariant();

        if (hotel == "H102")
        {
            return new BookingResponse(
                IsSuccess: false,
                ReservationReference: null,
                TotalAmountInr: 0m,
                Message: $"Hotel {hotel} is currently unavailable via Internal Provider.");
        }

        if (hotel != "H101")
        {
            return new BookingResponse(
                IsSuccess: false,
                ReservationReference: null,
                TotalAmountInr: 0m,
                Message: $"Unknown hotel code '{hotel}' in Internal Provider.");
        }

        string reference = $"INT-{++_sequence}";
        return new BookingResponse(
            IsSuccess: true,
            ReservationReference: reference,
            TotalAmountInr: request.TotalAmountInr,
            Message: $"Booking confirmed at {hotel} ({request.RoomType}, {request.Nights} night(s)).");
    }
}