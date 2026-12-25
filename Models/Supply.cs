using System;
using System.Collections.Generic;

namespace WarehouseApp.Models;

public partial class Supply
{
    public int Id { get; set; }
    public DateOnly SupplyDate { get; set; }
    public int SupplierId { get; set; }
    public int EmployeeId { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;
    public virtual Employee Employee { get; set; } = null!;
    public virtual ICollection<SupplyItem> SupplyItems { get; set; } = new List<SupplyItem>();
}
