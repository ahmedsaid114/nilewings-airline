using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace NileWings.Web.Models;

/// <summary>
/// The application user. Everything Identity needs (email, password hash, phone, lockout)
/// comes from IdentityUser; the three extra columns are the ones this project needs.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(150)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public LoyaltyAccount? LoyaltyAccount { get; set; }
}
