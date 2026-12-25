using System.Collections.Generic;

namespace WarehouseApp.Models;

public partial class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();
}
