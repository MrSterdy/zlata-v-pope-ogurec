using System.Collections.Generic;

namespace WarehouseApp.Models;

public partial class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int CategoryId { get; set; }
    public string Unit { get; set; } = null!;
    public int MinStock { get; set; }
    public int CurrentStock { get; set; }

    public virtual Category Category { get; set; } = null!;
    public virtual ICollection<SupplyItem> SupplyItems { get; set; } = new List<SupplyItem>();
}
