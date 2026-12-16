using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class Ticket
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int FlightId { get; set; }

    public int PassengerId { get; set; }

    [Display(Name = "Seat")]
    public int? FlightSeatId { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "Ticket number")]
    public string TicketNumber { get; set; } = string.Empty;

    public CabinClass CabinClass { get; set; } = CabinClass.Economy;

    [Display(Name = "Fare")]
    public decimal FareAmount { get; set; }

    [Display(Name = "Tax")]
    public decimal TaxAmount { get; set; }

    public TicketStatus Status { get; set; } = TicketStatus.Issued;

    [Display(Name = "Checked in at")]
    public DateTime? CheckedInAt { get; set; }

    [Display(Name = "Baggage (kg)")]
    public int BaggageAllowanceKg { get; set; } = 23;

    // Navigation
    public Booking? Booking { get; set; }
    public Flight? Flight { get; set; }
    public Passenger? Passenger { get; set; }
    public FlightSeat? FlightSeat { get; set; }
}
