namespace SakilaApp.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public int StoreId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int AddressId { get; set; }
    public string Active { get; set; } = "Y";
    public DateTime CreateDate { get; set; }
    public DateTime LastUpdate { get; set; }
    public bool IsDeleted { get; set; }
}
