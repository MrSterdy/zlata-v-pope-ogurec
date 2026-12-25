using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using WarehouseApp.Models;

namespace WarehouseApp.Windows;

public partial class SupplyItemAddWindow : Window
{
    private readonly int _supplyId;

    public SupplyItemAddWindow() : this(0) { }

    public SupplyItemAddWindow(int supplyId)
    {
        _supplyId = supplyId;
        InitializeComponent();

        using var db = new AppDbContext();
        var products = db.Products.OrderBy(p => p.Name).ToList();
        ProductBox.ItemsSource = products;
        if (products.Count > 0) ProductBox.SelectedIndex = 0;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (ProductBox.SelectedItem is not Product selectedProduct)
        {
            ErrorText.Text = "Выберите товар.";
            return;
        }

        if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity <= 0)
        {
            ErrorText.Text = "Количество должно быть больше 0.";
            return;
        }

        string priceText = (PriceBox.Text ?? "").Trim().Replace(',', '.');
        if (!decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price < 0)
        {
            ErrorText.Text = "Введите корректную цену.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            db.SupplyItems.Add(new SupplyItem
            {
                SupplyId = _supplyId,
                ProductId = selectedProduct.Id,
                Quantity = quantity,
                Price = price
            });

            var product = db.Products.First(p => p.Id == selectedProduct.Id);
            product.CurrentStock += quantity;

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
