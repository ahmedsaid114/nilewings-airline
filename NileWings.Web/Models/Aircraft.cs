using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class Aircraft
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "Tail number")]
    public string TailNumber { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Model { get; set; } = string.Empty;

    [Range(0, 500)]
    [Display(Name = "Economy seats")]
    public int EconomySeats { get; set; }

    [Range(0, 100)]
    [Display(Name = "Business seats")]
    public int BusinessSeats { get; set; }

    public AircraftStatus Status { get; set; } = AircraftStatus.Active;

    // Navigation
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<Flight> Flights { get; set; } = new List<Flight>();
}
