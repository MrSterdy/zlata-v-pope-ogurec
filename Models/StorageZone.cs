namespace WarehouseApp.Models;

public partial class StorageZone
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public virtual Warehouse Warehouse { get; set; } = null!;
}
