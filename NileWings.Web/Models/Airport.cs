using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class Airport
{
    public int Id { get; set; }

    [Required, StringLength(3)]
    [Display(Name = "IATA code")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Country { get; set; } = string.Empty;

    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }

    [Required, StringLength(60)]
    [Display(Name = "Time zone")]
    public string TimeZoneId { get; set; } = "Africa/Cairo";

    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Route> OriginRoutes { get; set; } = new List<Route>();
    public ICollection<Route> DestinationRoutes { get; set; } = new List<Route>();
}
