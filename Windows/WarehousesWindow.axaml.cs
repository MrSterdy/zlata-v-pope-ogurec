using System.Linq;
using Avalonia.Controls;
using WarehouseApp.Models;

namespace WarehouseApp.Windows;

public partial class WarehousesWindow : Window
{
    public WarehousesWindow()
    {
        InitializeComponent();

        using var db = new AppDbContext();
        WarehousesList.ItemsSource = db.Warehouses.OrderBy(w => w.Id).ToList();
    }

    private void OnWarehouseSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (WarehousesList.SelectedItem is not Warehouse warehouse)
        {
            ZonesList.ItemsSource = null;
            return;
        }

        using var db = new AppDbContext();
        ZonesList.ItemsSource = db.StorageZones
            .Where(z => z.WarehouseId == warehouse.Id)
            .OrderBy(z => z.Name)
            .ToList();
    }
}
