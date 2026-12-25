using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using WarehouseApp.Models;

namespace WarehouseApp.Windows;

public partial class ProductsWindow : Window
{
    private List<Product> _all = new();

    public ProductsWindow()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        StatusText.Text = "";
        using var db = new AppDbContext();
        _all = db.Products.Include(p => p.Category).ToList();

        var categories = new List<string> { "Все категории" };
        categories.AddRange(db.Categories.Select(c => c.Name).OrderBy(n => n));
        CategoryBox.ItemsSource = categories;
        CategoryBox.SelectedIndex = 0;

        Apply();
    }

    private void Apply()
    {
        if (ProductsList == null) return;
        var list = _all.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            var q = SearchBox.Text.Trim().ToLower();
            list = list.Where(p => p.Name.ToLower().Contains(q));
        }

        if (CategoryBox.SelectedIndex > 0 && CategoryBox.SelectedItem is string cat)
            list = list.Where(p => p.Category.Name == cat);

        if (SortBox.SelectedIndex == 1)
            list = list.OrderBy(p => p.Name);
        else if (SortBox.SelectedIndex == 2)
            list = list.OrderByDescending(p => p.Name);

        ProductsList.ItemsSource = list.ToList();
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e) => Apply();
    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e) => Apply();

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        CategoryBox.SelectedIndex = 0;
        SortBox.SelectedIndex = 0;
        Apply();
    }

    private async void OnAddClick(object? sender, RoutedEventArgs e)
    {
        await new ProductEditWindow().ShowDialog(this);
        LoadData();
    }

    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (ProductsList.SelectedItem is not Product item) return;
        await new ProductEditWindow(item).ShowDialog(this);
        LoadData();
    }

    private void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (ProductsList.SelectedItem is not Product item) return;
        try
        {
            using var db = new AppDbContext();
            db.Products.Remove(item);
            db.SaveChanges();
            LoadData();
        }
        catch (Exception)
        {
            StatusText.Text = "Невозможно удалить товар: он используется в поставках.";
        }
    }
}
