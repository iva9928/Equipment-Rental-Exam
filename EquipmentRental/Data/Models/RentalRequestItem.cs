namespace EquipmentRental.Models;

public class RentalRequestItem
{
    public int RentalRequestId { get; set; }
    public RentalRequest RentalRequest { get; set; } = null!;

    public int EquipmentItemId { get; set; }
    public EquipmentItem EquipmentItem { get; set; } = null!;

    public int Quantity { get; set; }
}