using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Clinic.Models;

namespace Clinic.Windows;

public partial class AppointmentEditWindow : Window
{
    private readonly Appointment? _item;

    public AppointmentEditWindow() : this(null) { }

    public AppointmentEditWindow(Appointment? item)
    {
        _item = item;
        InitializeComponent();

        using var db = new AppDbContext();
        DoctorIdBox.ItemsSource = db.Doctors.ToList();
        PatientIdBox.ItemsSource = db.Patients.ToList();

        if (_item != null)
        {
            DoctorIdBox.SelectedItem = db.Doctors.FirstOrDefault(x => x.Id == _item.DoctorId);
            PatientIdBox.SelectedItem = db.Patients.FirstOrDefault(x => x.Id == _item.PatientId);
            VisitDateBox.Text = _item.VisitDate.ToString("dd.MM.yyyy");
            PriceBox.Text = _item.Price.ToString();
            StatusBox.Text = _item.Status;
        }
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            using var db = new AppDbContext();
            var entity = _item ?? new Appointment();

            if (DoctorIdBox.SelectedItem is Doctor sel_DoctorId) entity.DoctorId = sel_DoctorId.Id;
            if (PatientIdBox.SelectedItem is Patient sel_PatientId) entity.PatientId = sel_PatientId.Id;
            entity.VisitDate = DateOnly.Parse(VisitDateBox.Text ?? "");
            entity.Price = decimal.Parse(PriceBox.Text ?? "0");
            entity.Status = StatusBox.Text ?? "";

            if (_item == null) db.Appointments.Add(entity);
            else db.Appointments.Update(entity);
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
