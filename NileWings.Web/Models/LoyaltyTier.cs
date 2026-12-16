using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class LoyaltyTier
{
    public int Id { get; set; }

    [Required, StringLength(40)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Minimum lifetime points")]
    public int MinLifetimePoints { get; set; }

    [Range(1, 10)]
    [Display(Name = "Earn multiplier")]
    public decimal EarnMultiplier { get; set; } = 1m;

    [Display(Name = "Free baggage (kg)")]
    public int FreeBaggageKg { get; set; } = 23;

    [StringLength(300)]
    public string? PerksEn { get; set; }

    [StringLength(300)]
    public string? PerksAr { get; set; }

    // Navigation
    public ICollection<LoyaltyAccount> Accounts { get; set; } = new List<LoyaltyAccount>();
}
