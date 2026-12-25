using System.Collections.Generic;

namespace WarehouseApp.Models;

public partial class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string? Position { get; set; }
    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();
}
