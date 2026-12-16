using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class Route
{
    public int Id { get; set; }

    [Display(Name = "Origin airport")]
    public int OriginAirportId { get; set; }

    [Display(Name = "Destination airport")]
    public int DestinationAirportId { get; set; }

    [Range(1, 5000)]
    [Display(Name = "Distance (km)")]
    public int DistanceKm { get; set; }

    [Range(1, 1440)]
    [Display(Name = "Duration (minutes)")]
    public int EstimatedDurationMin { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public Airport? OriginAirport { get; set; }
    public Airport? DestinationAirport { get; set; }
    public ICollection<Flight> Flights { get; set; } = new List<Flight>();
    public ICollection<PricingRule> PricingRules { get; set; } = new List<PricingRule>();
}
