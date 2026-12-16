using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

/// <summary>
/// One seat on one flight. This is the row that prevents double booking: Status + HeldUntilUtc + RowVersion.
/// </summary>
public class FlightSeat
{
    public int Id { get; set; }

    public int FlightId { get; set; }

    public int SeatId { get; set; }

    public SeatStatus Status { get; set; } = SeatStatus.Available;

    [StringLength(450)]
    [Display(Name = "Held by")]
    public string? HeldByUserId { get; set; }

    [Display(Name = "Held until")]
    public DateTime? HeldUntilUtc { get; set; }

    [Timestamp]
    public byte[]? RowVersion { get; set; }

    // Navigation
    public Flight? Flight { get; set; }
    public Seat? Seat { get; set; }
    public Ticket? Ticket { get; set; }
}
