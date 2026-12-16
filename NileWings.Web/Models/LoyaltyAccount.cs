using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class LoyaltyAccount
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int TierId { get; set; }

    [Display(Name = "Points balance")]
    public int PointsBalance { get; set; }

    [Display(Name = "Lifetime points")]
    public int LifetimePoints { get; set; }

    [Display(Name = "Member since")]
    public DateTime MemberSince { get; set; } = DateTime.UtcNow;

    [Timestamp]
    public byte[]? RowVersion { get; set; }

    // Navigation
    public ApplicationUser? User { get; set; }
    public LoyaltyTier? Tier { get; set; }
    public ICollection<PointTransaction> Transactions { get; set; } = new List<PointTransaction>();
}
