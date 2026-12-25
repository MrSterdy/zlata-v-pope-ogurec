using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using WarehouseApp.Models;

namespace WarehouseApp.Windows;

public partial class SuppliesWindow : Window
{
    public SuppliesWindow()
    {
        InitializeComponent();
        LoadSupplies();
    }

    private void LoadSupplies()
    {
        StatusText.Text = "";
        using var db = new AppDbContext();
        SuppliesList.ItemsSource = db.Supplies
            .Include(s => s.Supplier)
            .Include(s => s.Employee)
            .OrderByDescending(s => s.SupplyDate)
            .ToList();
        ItemsList.ItemsSource = null;
    }

    private void LoadItems(int supplyId)
    {
        using var db = new AppDbContext();
        ItemsList.ItemsSource = db.SupplyItems
            .Include(i => i.Product)
            .Where(i => i.SupplyId == supplyId)
            .ToList();
    }

    private void OnSupplySelected(object? sender, SelectionChangedEventArgs e)
    {
        if (SuppliesList.SelectedItem is Supply supply)
            LoadItems(supply.Id);
        else
            ItemsList.ItemsSource = null;
    }

    private async void OnAddSupplyClick(object? sender, RoutedEventArgs e)
    {
        await new SupplyEditWindow().ShowDialog(this);
        LoadSupplies();
    }

    private void OnDeleteSupplyClick(object? sender, RoutedEventArgs e)
    {
        if (SuppliesList.SelectedItem is not Supply supply) return;
        try
        {
            using var db = new AppDbContext();
            db.Supplies.Remove(supply);
            db.SaveChanges();
            LoadSupplies();
        }
        catch (Exception)
        {
            StatusText.Text = "Невозможно удалить поставку: в ней есть связанные позиции товаров.";
        }
    }

    private async void OnAddItemClick(object? sender, RoutedEventArgs e)
    {
        if (SuppliesList.SelectedItem is not Supply supply)
        {
            StatusText.Text = "Сначала выберите поставку.";
            return;
        }

        StatusText.Text = "";
        await new SupplyItemAddWindow(supply.Id).ShowDialog(this);
        LoadItems(supply.Id);
    }
}
