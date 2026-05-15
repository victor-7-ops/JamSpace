using System.ComponentModel.DataAnnotations;

namespace JamSpace.Shared.Models;

public class User
{
    [Key]
    public int UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public RoleEnum Role { get; set; }

    // Navigation properties
    public ICollection<Band> Bands { get; set; } = new List<Band>();
}
