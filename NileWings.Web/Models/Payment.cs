using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class Payment
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public decimal Amount { get; set; }

    [Required, StringLength(3)]
    public string Currency { get; set; } = "EGP";

    public PaymentMethod Method { get; set; } = PaymentMethod.Card;

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    [StringLength(80)]
    [Display(Name = "Provider reference")]
    public string? ProviderRef { get; set; }

    [StringLength(80)]
    [Display(Name = "Idempotency key")]
    public string? IdempotencyKey { get; set; }

    [Display(Name = "Refunded amount")]
    public decimal RefundedAmount { get; set; }

    [Display(Name = "Created")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Paid at")]
    public DateTime? PaidAt { get; set; }

    // Navigation
    public Booking? Booking { get; set; }
}
