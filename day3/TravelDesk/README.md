# TravelDesk — Corporate Travel Booking Integration

**Assignment 03:** Adapter Design Pattern (Structural)  
**Technology:** C#, .NET 10 Console Application  

---

## 1. Overview & Integration Challenge

### The Original Integration Challenge
TravelDesk originally supported only its internal hotel booking provider through a unified contract (`IHotelBookingProvider`). Integrating a newly partnered legacy hotel provider directly into the main booking workflow introduced several problems:
- **Incompatible contracts:** The legacy system expects `yyyyMMdd` arrival/departure date strings, `STD`/`DLX` room codes, integer paise instead of decimal INR, and returns numeric result codes (`0`, `1`, `2`).
- **Tight coupling:** Embedding legacy conversions inside `TravelDeskBookingService` would tie core business logic to a specific external vendor.
- **Poor maintainability:** Every additional provider would add more conditional branches and duplicated conversion code.

### Role of the Adapter Pattern
The **Adapter design pattern** wraps the incompatible `LegacyHotelBookingSystem` inside `LegacyHotelBookingAdapter`, which implements TravelDesk's existing `IHotelBookingProvider` interface. The adapter translates requests and normalizes responses so both providers run through the exact same booking workflow without modifying the legacy system's public contract.

### Why Adapter Is a Structural Pattern
Structural design patterns focus on **how classes and objects are composed** to form larger, compatible structures. Adapter neither controls object instantiation (creational) nor defines runtime communication/algorithms between objects (behavioral); instead, it bridges two incompatible interfaces structurally so they can work together seamlessly.

---

## 2. Project Structure

```text
TravelDesk/
├── TravelDesk.csproj
├── Program.cs
├── Models/
│   ├── BookingRequest.cs
│   ├── BookingResponse.cs
│   └── BookingHistoryEntry.cs
├── Contracts/
│   └── IHotelBookingProvider.cs
├── Providers/
│   └── InternalHotelBookingProvider.cs
├── Legacy/
│   ├── LegacyBookingRequest.cs
│   ├── LegacyBookingResponse.cs
│   └── LegacyHotelBookingSystem.cs
├── Adapters/
│   └── LegacyHotelBookingAdapter.cs
├── Services/
│   └── TravelDeskBookingService.cs
└── README.md
```

---

## 3. Prerequisites & Execution Steps

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/) (`dotnet --version` should report `10.x`)
- Visual Studio 2026 or VS Code

### Running the Application
1. Open a terminal in the `TravelDesk` project directory.
2. Build and run the console application:

   ```bash
   dotnet run
   ```

3. Use menu options `1`–`4` to book via the internal provider, book via the legacy provider, view successful booking history, or exit.

---

## 4. Provider Contract Mapping

| TravelDesk Contract (`BookingRequest`) | Legacy Contract (`LegacyBookingRequest`) | Conversion in `LegacyHotelBookingAdapter` |
|---|---|---|
| `EmployeeId` (`EMP1001`) | `CustomerReference` (`EMP1001`) | Direct pass-through |
| `HotelCode` (`H101`) | `PropertyReference` (`H101`) | Uppercase pass-through |
| `CheckInDate` (`2027-01-15`) | `ArrivalDate` (`20270115`) | Formatted as `yyyyMMdd` |
| `Nights` (`2`) | `DepartureDate` (`20270117`) | `CheckInDate.AddDays(Nights)` formatted as `yyyyMMdd` |
| `RoomType` (`Standard` / `Deluxe`) | `RoomClass` (`STD` / `DLX`) | Mapped `Standard -> STD`, `Deluxe -> DLX` |
| `TotalAmountInr` (`4500.50m`) | `ChargeInPaise` (`450050`) | Exact `decimal` multiplication by `100` to `int` |

**Legacy Response Normalization:**
- `ResultCode == 0` -> `IsSuccess = true`, `ReservationReference = ConfirmationNumber`, `TotalAmountInr = ChargedAmountInPaise / 100m`.
- `ResultCode == 1` -> `IsSuccess = false`, unavailable message, `TotalAmountInr = 0m`.
- `ResultCode == 2` -> `IsSuccess = false`, invalid-request message, `TotalAmountInr = 0m`.

### Proof of Zero Duplication in Main Workflow
`TravelDeskBookingService.ProcessBooking(IHotelBookingProvider provider, BookingRequest request)` contains **no references** to `TravelDesk.Legacy`, `yyyyMMdd` formatting, `STD`/`DLX` codes, or paise arithmetic. All validation runs once before calling `provider.BookHotel(request)`, and all legacy conversions are strictly isolated inside `LegacyHotelBookingAdapter`.

---

## 5. Acceptance Test Summary

| ID | Action | Expected Behavior | Status |
|---|---|---|---|
| **A01** | Internal: `EMP1001`, `H101`, `2027-01-15`, `2` nights, `Standard`, `4500.50` | Normalized success response and recorded in history | Pass |
| **A02** | Legacy: same inputs as A01 | Legacy receives `20270115`, `20270117`, `STD`, `450050` paise; normalized success | Pass |
| **A03** | Legacy: `H101`, `Deluxe`, `1` night, `6000.25` | Legacy receives `DLX`, `600025` paise; normalized total `INR 6000.25` | Pass |
| **A04** | Legacy: `H102`, valid request | Unavailable message (`ResultCode = 1`); not added to history | Pass |
| **A05** | Legacy: unknown hotel `H999` | Invalid-request response (`ResultCode = 2`); not added to history | Pass |
| **A06** | Nights `0` or `31`; invalid calendar date | Validation error; provider is not called | Pass |
| **A07** | Invalid room type or amount with greater than 2 decimal places | Validation error; provider is not called | Pass |
| **A08** | Legacy: arrival `2027-01-31`, `2` nights | Legacy departure calculated as `20270202` | Pass |
| **A09** | Switch between internal and legacy providers | Same common workflow and consistent normalized response fields | Pass |
| **A10** | Display history after mixed successful and failed bookings | Only successful bookings appear in history | Pass |
