using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class Flight
{
    public int Id { get; set; }

    [Required, StringLength(10)]
    [Display(Name = "Flight number")]
    public string FlightNumber { get; set; } = string.Empty;

    public int RouteId { get; set; }

    public int AircraftId { get; set; }

    [Display(Name = "Departure (UTC)")]
    public DateTime DepartureUtc { get; set; }

    [Display(Name = "Arrival (UTC)")]
    public DateTime ArrivalUtc { get; set; }

    [StringLength(10)]
    public string? Gate { get; set; }

    public FlightStatus Status { get; set; } = FlightStatus.Scheduled;

    // Navigation
    public Route? Route { get; set; }
    public Aircraft? Aircraft { get; set; }
    public ICollection<FlightSeat> FlightSeats { get; set; } = new List<FlightSeat>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
