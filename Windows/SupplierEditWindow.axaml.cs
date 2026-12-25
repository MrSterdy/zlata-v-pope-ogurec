using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using WarehouseApp.Models;

namespace WarehouseApp.Windows;

public partial class SupplierEditWindow : Window
{
    private readonly Supplier? _item;

    public SupplierEditWindow() : this(null) { }

    public SupplierEditWindow(Supplier? item)
    {
        _item = item;
        InitializeComponent();

        if (_item != null)
        {
            NameBox.Text = _item.Name;
            PhoneBox.Text = _item.Phone;
            EmailBox.Text = _item.Email;
        }
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text) ||
            string.IsNullOrWhiteSpace(PhoneBox.Text) ||
            string.IsNullOrWhiteSpace(EmailBox.Text))
        {
            ErrorText.Text = "Заполните все обязательные поля.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var entity = _item == null ? new Supplier() : db.Suppliers.First(s => s.Id == _item.Id);

            entity.Name = NameBox.Text.Trim();
            entity.Phone = PhoneBox.Text.Trim();
            entity.Email = EmailBox.Text.Trim();

            if (_item == null) db.Suppliers.Add(entity);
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
