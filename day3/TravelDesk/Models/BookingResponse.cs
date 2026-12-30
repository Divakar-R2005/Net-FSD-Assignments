namespace TravelDesk.Models;

public sealed record BookingResponse(
    bool IsSuccess,
    string? ReservationReference,
    decimal TotalAmountInr,
    string Message);