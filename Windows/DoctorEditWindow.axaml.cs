using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Clinic.Models;

namespace Clinic.Windows;

public partial class DoctorEditWindow : Window
{
    private readonly Doctor? _item;

    public DoctorEditWindow() : this(null) { }

    public DoctorEditWindow(Doctor? item)
    {
        _item = item;
        InitializeComponent();

        if (_item != null)
        {
            FullNameBox.Text = _item.FullName;
            SpecialtyBox.Text = _item.Specialty;
        }
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            using var db = new AppDbContext();
            var entity = _item ?? new Doctor();

            entity.FullName = FullNameBox.Text ?? "";
            entity.Specialty = SpecialtyBox.Text ?? "";

            if (_item == null) db.Doctors.Add(entity);
            else db.Doctors.Update(entity);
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
