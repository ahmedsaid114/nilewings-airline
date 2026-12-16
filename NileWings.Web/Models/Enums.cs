namespace NileWings.Web.Models;

public enum CabinClass
{
    Economy = 1,
    Business = 2
}

public enum AircraftStatus
{
    Active = 1,
    Maintenance = 2,
    Retired = 3
}

public enum FlightStatus
{
    Scheduled = 1,
    Delayed = 2,
    Boarding = 3,
    Departed = 4,
    Arrived = 5,
    Cancelled = 6
}

public enum SeatStatus
{
    Available = 1,
    Held = 2,
    Booked = 3,
    Blocked = 4
}

public enum BookingStatus
{
    Pending = 1,
    Confirmed = 2,
    Cancelled = 3,
    Expired = 4
}

public enum PaymentMethod
{
    Card = 1,
    Wallet = 2,
    BankTransfer = 3,
    Cash = 4
}

public enum PaymentStatus
{
    Pending = 1,
    Paid = 2,
    Failed = 3,
    Refunded = 4,
    PartiallyRefunded = 5
}

public enum PassengerType
{
    Adult = 1,
    Child = 2,
    Infant = 3
}

public enum Gender
{
    Male = 1,
    Female = 2
}

public enum DocumentType
{
    NationalId = 1,
    Passport = 2
}

public enum TicketStatus
{
    Issued = 1,
    CheckedIn = 2,
    Used = 3,
    Cancelled = 4,
    Refunded = 5
}

public enum PointTransactionType
{
    Earn = 1,
    Redeem = 2,
    Expire = 3,
    Adjust = 4
}
