using Avalonia.Controls;
using Avalonia.Interactivity;
using WarehouseApp.Windows;

namespace WarehouseApp;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void OnOpenProducts(object? sender, RoutedEventArgs e) => new ProductsWindow().Show(this);
    private void OnOpenWarehouses(object? sender, RoutedEventArgs e) => new WarehousesWindow().Show(this);
    private void OnOpenSuppliers(object? sender, RoutedEventArgs e) => new SuppliersWindow().Show(this);
    private void OnOpenSupplies(object? sender, RoutedEventArgs e) => new SuppliesWindow().Show(this);
}
