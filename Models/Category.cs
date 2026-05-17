using System.ComponentModel.DataAnnotations.Schema;

namespace SakilaApp.Models;

public class Category
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public byte CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime LastUpdate { get; set; }
    public bool IsDeleted { get; set; }
}
