using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

/// <summary>
/// Price of a route for one cabin class: distance x rate per km + base fee, never below the minimum fare.
/// </summary>
public class PricingRule
{
    public int Id { get; set; }

    public int RouteId { get; set; }

    public CabinClass CabinClass { get; set; } = CabinClass.Economy;

    [Range(0.0001, 100)]
    [Display(Name = "Rate per km")]
    public decimal RatePerKm { get; set; }

    [Display(Name = "Base fee")]
    public decimal BaseFee { get; set; }

    [Display(Name = "Minimum fare")]
    public decimal MinFare { get; set; }

    [Display(Name = "Effective from")]
    public DateOnly? EffectiveFrom { get; set; }

    [Display(Name = "Effective to")]
    public DateOnly? EffectiveTo { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public Route? Route { get; set; }
}
