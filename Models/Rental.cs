namespace SakilaApp.Models;

public class Rental
{
    public int RentalId { get; set; }
    public DateTime RentalDate { get; set; }
    public int InventoryId { get; set; }
    public int CustomerId { get; set; }
    public DateTime? ReturnDate { get; set; }
    public byte StaffId { get; set; }
    public DateTime LastUpdate { get; set; }
    public bool IsDeleted { get; set; }

    public virtual Inventory? Inventory { get; set; }
    public virtual Customer? Customer { get; set; }
}
