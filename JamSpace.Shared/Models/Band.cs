using System.ComponentModel.DataAnnotations;

namespace JamSpace.Shared.Models;

public class Band
{
    [Key]
    public int BandId { get; set; }

    public int? UserId { get; set; }

    [Required]
    [MaxLength(150)]
    public string BandName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string ContactPerson { get; set; } = string.Empty;

    // Navigation properties
    public User? User { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
