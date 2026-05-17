namespace SakilaApp.Models;

public class Store
{
    public int StoreId { get; set; }
    public byte ManagerStaffId { get; set; }
    public int AddressId { get; set; }
    public DateTime LastUpdate { get; set; }
    public bool IsDeleted { get; set; }
}
