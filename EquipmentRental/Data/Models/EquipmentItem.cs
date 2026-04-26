using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models;

public class EquipmentItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string Name { get; set; } = null!;

    [MaxLength(255)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    public string? ImageUrl { get; set; }

    [Required]
    public string Condition { get; set; } = null!;

    public ICollection<RentalRequestItem> RentalRequestItems { get; set; } = new List<RentalRequestItem>();
}