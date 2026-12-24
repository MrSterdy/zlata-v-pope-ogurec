using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Clinic.Models;

namespace Clinic.Windows;

public partial class PatientEditWindow : Window
{
    private readonly Patient? _item;

    public PatientEditWindow() : this(null) { }

    public PatientEditWindow(Patient? item)
    {
        _item = item;
        InitializeComponent();

        if (_item != null)
        {
            FullNameBox.Text = _item.FullName;
            PhoneBox.Text = _item.Phone;
            BirthDateBox.Text = _item.BirthDate?.ToString("dd.MM.yyyy");
        }
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            using var db = new AppDbContext();
            var entity = _item ?? new Patient();

            entity.FullName = FullNameBox.Text ?? "";
            entity.Phone = PhoneBox.Text ?? "";
            entity.BirthDate = string.IsNullOrWhiteSpace(BirthDateBox.Text) ? null : DateOnly.Parse(BirthDateBox.Text);

            if (_item == null) db.Patients.Add(entity);
            else db.Patients.Update(entity);
            db.SaveChanges();
            Close();
        }
        catch (Exception ex)
        {
            ErrorText.Text = ex.Message;
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e) => Close();
}
