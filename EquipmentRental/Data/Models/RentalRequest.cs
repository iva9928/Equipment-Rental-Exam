using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models;

public class RentalRequest
{
    public int Id { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [MaxLength(255)]
    public string Purpose { get; set; } = null!;

    public string Status { get; set; } = "Pending";

    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;

    public ICollection<RentalRequestItem> Items { get; set; } = new List<RentalRequestItem>();
}