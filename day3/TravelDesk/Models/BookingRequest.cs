namespace TravelDesk.Models;

public sealed record BookingRequest(
    string EmployeeId,
    string HotelCode,
    DateOnly CheckInDate,
    int Nights,
    string RoomType,
    decimal TotalAmountInr);