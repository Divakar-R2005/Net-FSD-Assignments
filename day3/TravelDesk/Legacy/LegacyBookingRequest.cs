namespace TravelDesk.Legacy;

public sealed class LegacyBookingRequest
{
    public required string CustomerReference { get; init; }
    public required string PropertyReference { get; init; }
    public required string ArrivalDate { get; init; }      // yyyyMMdd
    public required string DepartureDate { get; init; }    // yyyyMMdd
    public required string RoomClass { get; init; }        // STD or DLX
    public required int ChargeInPaise { get; init; }       // 1 INR = 100 paise
}