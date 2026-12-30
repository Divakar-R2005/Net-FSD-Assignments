namespace TravelDesk.Legacy;

public sealed class LegacyBookingResponse
{
    // 0 = success; 1 = unavailable; 2 = invalid request
    public required int ResultCode { get; init; }
    public required string ConfirmationNumber { get; init; }
    public required int ChargedAmountInPaise { get; init; }
}