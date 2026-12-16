using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class Booking
{
    public int Id { get; set; }

    [Required, StringLength(6)]
    [Display(Name = "PNR")]
    public string Pnr { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int FlightId { get; set; }

    public CabinClass CabinClass { get; set; } = CabinClass.Economy;

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    [Display(Name = "Fare total")]
    public decimal FareTotal { get; set; }

    [Display(Name = "Tax total")]
    public decimal TaxTotal { get; set; }

    [Display(Name = "Points discount")]
    public decimal PointsDiscount { get; set; }

    [Display(Name = "Total amount")]
    public decimal TotalAmount { get; set; }

    [Display(Name = "Points used")]
    public int PointsUsed { get; set; }

    [Display(Name = "Points earned")]
    public int PointsEarned { get; set; }

    [Required, StringLength(150), EmailAddress]
    [Display(Name = "Contact email")]
    public string ContactEmail { get; set; } = string.Empty;

    [Required, StringLength(30)]
    [Display(Name = "Contact phone")]
    public string ContactPhone { get; set; } = string.Empty;

    [Display(Name = "Created")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Expires")]
    public DateTime? ExpiresAt { get; set; }

    public DateTime? ConfirmedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    [Timestamp]
    public byte[]? RowVersion { get; set; }

    // Navigation
    public ApplicationUser? User { get; set; }
    public Flight? Flight { get; set; }
    public ICollection<Passenger> Passengers { get; set; } = new List<Passenger>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();
}
