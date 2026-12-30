using TravelDesk.Models;

namespace TravelDesk.Contracts;

public interface IHotelBookingProvider
{
    string ProviderName { get; }
    BookingResponse BookHotel(BookingRequest request);
}