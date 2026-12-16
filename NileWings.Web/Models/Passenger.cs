using System.ComponentModel.DataAnnotations;

namespace NileWings.Web.Models;

public class Passenger
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    [Required, StringLength(80)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Passenger type")]
    public PassengerType PassengerType { get; set; } = PassengerType.Adult;

    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateOnly DateOfBirth { get; set; }

    public Gender? Gender { get; set; }

    [Display(Name = "Document type")]
    public DocumentType? DocumentType { get; set; }

    [StringLength(30)]
    [Display(Name = "Document number")]
    public string? DocumentNumber { get; set; }

    [StringLength(60)]
    public string? Nationality { get; set; }

    // Navigation
    public Booking? Booking { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
