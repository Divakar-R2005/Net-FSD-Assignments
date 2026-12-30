namespace TravelDesk.Legacy;

public sealed class LegacyHotelBookingSystem
{
    private int _confirmationCounter = 5000;

    public LegacyBookingResponse SubmitReservation(LegacyBookingRequest request)
    {
        // Diagnostic evidence of exact legacy contract values received (for A02, A03, A08)
        Console.WriteLine(
            $"  [Legacy Provider Diagnostic] Received -> Customer='{request.CustomerReference}', " +
            $"Property='{request.PropertyReference}', Arrival='{request.ArrivalDate}', " +
            $"Departure='{request.DepartureDate}', RoomClass='{request.RoomClass}', " +
            $"Charge={request.ChargeInPaise} paise");

        string property = request.PropertyReference.ToUpperInvariant();
        bool validProperty = property is "H101" or "H102";
        bool validRoomClass = request.RoomClass is "STD" or "DLX";

        if (!validProperty || !validRoomClass || request.ChargeInPaise <= 0)
        {
            return new LegacyBookingResponse
            {
                ResultCode = 2,
                ConfirmationNumber = string.Empty,
                ChargedAmountInPaise = 0
            };
        }

        if (property == "H102")
        {
            return new LegacyBookingResponse
            {
                ResultCode = 1,
                ConfirmationNumber = string.Empty,
                ChargedAmountInPaise = 0
            };
        }

        return new LegacyBookingResponse
        {
            ResultCode = 0,
            ConfirmationNumber = $"LEG-{++_confirmationCounter}",
            ChargedAmountInPaise = request.ChargeInPaise
        };
    }
}