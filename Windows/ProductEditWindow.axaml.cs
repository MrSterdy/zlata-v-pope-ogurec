using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using WarehouseApp.Models;

namespace WarehouseApp.Windows;

public partial class ProductEditWindow : Window
{
    private readonly Product? _item;

    public ProductEditWindow() : this(null) { }

    public ProductEditWindow(Product? item)
    {
        _item = item;
        InitializeComponent();

        using var db = new AppDbContext();
        var categories = db.Categories.OrderBy(c => c.Name).ToList();
        CategoryBox.ItemsSource = categories;

        if (_item != null)
        {
            NameBox.Text = _item.Name;
            CategoryBox.SelectedItem = categories.FirstOrDefault(c => c.Id == _item.CategoryId);
            UnitBox.Text = _item.Unit;
            MinStockBox.Text = _item.MinStock.ToString();
            CurrentStockBox.Text = _item.CurrentStock.ToString();
        }
        else if (categories.Count > 0)
        {
            CategoryBox.SelectedIndex = 0;
        }
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text) ||
            string.IsNullOrWhiteSpace(UnitBox.Text) ||
            CategoryBox.SelectedItem is not Category cat)
        {
            ErrorText.Text = "Заполните все обязательные поля.";
            return;
        }

        if (!int.TryParse(MinStockBox.Text, out int minStock) || minStock < 0 ||
            !int.TryParse(CurrentStockBox.Text, out int currentStock) || currentStock < 0)
        {
            ErrorText.Text = "Остатки должны быть целыми неотрицательными числами.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var entity = _item == null ? new Product() : db.Products.First(p => p.Id == _item.Id);

            entity.Name = NameBox.Text.Trim();
            entity.CategoryId = cat.Id;
            entity.Unit = UnitBox.Text.Trim();
            entity.MinStock = minStock;
            entity.CurrentStock = currentStock;

            if (_item == null) db.Products.Add(entity);
            db.SaveChanges();
            Close();
        }
        catch (Exception ex)
        {
            ErrorText.Text = ex.InnerException?.Message ?? ex.Message;
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e) => Close();
}
