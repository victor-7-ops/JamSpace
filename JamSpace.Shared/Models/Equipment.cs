using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JamSpace.Shared.Models;

public class Equipment
{
    [Key]
    public int EquipmentId { get; set; }

    [Required]
    [MaxLength(150)]
    public string EquipmentName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal HourlyRate { get; set; }

    public int TotalQuantity { get; set; }

    // Navigation properties
    public ICollection<BookingEquipment> BookingEquipments { get; set; } = new List<BookingEquipment>();
}
