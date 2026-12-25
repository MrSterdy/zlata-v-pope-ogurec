using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using WarehouseApp.Models;

namespace WarehouseApp.Windows;

public partial class SupplyEditWindow : Window
{
    public SupplyEditWindow()
    {
        InitializeComponent();
        DateBox.Text = DateOnly.FromDateTime(DateTime.Today).ToString("dd.MM.yyyy");

        using var db = new AppDbContext();
        var suppliers = db.Suppliers.OrderBy(s => s.Name).ToList();
        var employees = db.Employees.OrderBy(e => e.FullName).ToList();

        SupplierBox.ItemsSource = suppliers;
        EmployeeBox.ItemsSource = employees;
        if (suppliers.Count > 0) SupplierBox.SelectedIndex = 0;
        if (employees.Count > 0) EmployeeBox.SelectedIndex = 0;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (!DateOnly.TryParseExact((DateBox.Text ?? "").Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            ErrorText.Text = "Введите дату в формате ДД.ММ.ГГГГ.";
            return;
        }

        if (SupplierBox.SelectedItem is not Supplier supplier ||
            EmployeeBox.SelectedItem is not Employee employee)
        {
            ErrorText.Text = "Выберите поставщика и ответственного сотрудника.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            db.Supplies.Add(new Supply
            {
                SupplyDate = date,
                SupplierId = supplier.Id,
                EmployeeId = employee.Id
            });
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
