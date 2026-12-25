using System.Collections.Generic;

namespace WarehouseApp.Models;

public partial class Warehouse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public virtual ICollection<StorageZone> StorageZones { get; set; } = new List<StorageZone>();
}
