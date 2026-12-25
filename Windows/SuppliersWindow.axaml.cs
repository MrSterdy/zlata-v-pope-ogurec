using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using WarehouseApp.Models;

namespace WarehouseApp.Windows;

public partial class SuppliersWindow : Window
{
    private List<Supplier> _all = new();

    public SuppliersWindow()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        StatusText.Text = "";
        using var db = new AppDbContext();
        _all = db.Suppliers.OrderBy(s => s.Name).ToList();
        Apply();
    }

    private void Apply()
    {
        if (SuppliersList == null) return;
        var list = _all.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            var q = SearchBox.Text.Trim().ToLower();
            list = list.Where(s => s.Name.ToLower().Contains(q));
        }

        SuppliersList.ItemsSource = list.ToList();
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e) => Apply();

    private async void OnAddClick(object? sender, RoutedEventArgs e)
    {
        await new SupplierEditWindow().ShowDialog(this);
        LoadData();
    }

    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (SuppliersList.SelectedItem is not Supplier item) return;
        await new SupplierEditWindow(item).ShowDialog(this);
        LoadData();
    }

    private void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (SuppliersList.SelectedItem is not Supplier item) return;
        try
        {
            using var db = new AppDbContext();
            db.Suppliers.Remove(item);
            db.SaveChanges();
            LoadData();
        }
        catch (Exception)
        {
            StatusText.Text = "Невозможно удалить поставщика: у него есть связанные поставки.";
        }
    }
}
