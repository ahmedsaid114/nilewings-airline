using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

/// <summary>A physical seat inside one aircraft. The same seat exists on every flight that aircraft flies.</summary>
public class Seat
{
    public int Id { get; set; }

    public int AircraftId { get; set; }

    [Required, StringLength(6)]
    [Display(Name = "Seat number")]
    public string SeatNumber { get; set; } = string.Empty;

    [Display(Name = "Row")]
    public int RowNumber { get; set; }

    [Required, StringLength(2)]
    [Display(Name = "Column")]
    public string ColumnLetter { get; set; } = string.Empty;

    public CabinClass CabinClass { get; set; } = CabinClass.Economy;

    [Display(Name = "Window")]
    public bool IsWindow { get; set; }

    [Display(Name = "Aisle")]
    public bool IsAisle { get; set; }

    [Display(Name = "Exit row")]
    public bool IsExitRow { get; set; }

    // Navigation
    public Aircraft? Aircraft { get; set; }
    public ICollection<FlightSeat> FlightSeats { get; set; } = new List<FlightSeat>();
}
