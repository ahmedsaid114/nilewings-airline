using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class PointTransaction
{
    public int Id { get; set; }

    public int LoyaltyAccountId { get; set; }

    public int? BookingId { get; set; }

    public PointTransactionType Type { get; set; } = PointTransactionType.Earn;

    public int Points { get; set; }

    [Display(Name = "Balance after")]
    public int BalanceAfter { get; set; }

    [Display(Name = "Remaining points")]
    public int RemainingPoints { get; set; }

    [Display(Name = "Expires at")]
    public DateTime? ExpiresAt { get; set; }

    [Display(Name = "Created")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(300)]
    public string? Note { get; set; }

    // Navigation
    public LoyaltyAccount? LoyaltyAccount { get; set; }
    public Booking? Booking { get; set; }
}
