namespace WarehouseApp.Models;

public partial class SupplyItem
{
    public int Id { get; set; }
    public int SupplyId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public virtual Supply Supply { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}
