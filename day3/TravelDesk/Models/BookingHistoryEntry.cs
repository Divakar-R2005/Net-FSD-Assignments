namespace TravelDesk.Models;

public sealed record BookingHistoryEntry(
    string ProviderName,
    BookingRequest Request,
    BookingResponse Response,
    DateTime BookedAt);