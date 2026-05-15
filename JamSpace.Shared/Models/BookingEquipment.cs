using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JamSpace.Shared.Models;

public class BookingEquipment
{
    [Key]
    public int BookingEquipmentId { get; set; }

    public int BookingId { get; set; }

    public int EquipmentId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal HourlyRateSnapshot { get; set; }

    // Computed Field
    [NotMapped]
    public decimal Subtotal => Quantity * HourlyRateSnapshot * (Booking != null ? (decimal)Booking.DurationHours : 0m);

    // Navigation properties
    public Booking Booking { get; set; } = null!;
    public Equipment Equipment { get; set; } = null!;
}
