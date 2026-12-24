using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Clinic.Windows;

namespace Clinic;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void OnOpenAppointment(object? sender, RoutedEventArgs e) => new AppointmentWindow().Show(this);
    private void OnOpenDoctor(object? sender, RoutedEventArgs e) => new DoctorWindow().Show(this);
    private void OnOpenPatient(object? sender, RoutedEventArgs e) => new PatientWindow().Show(this);
    private void OnOpenUser(object? sender, RoutedEventArgs e) => new UserWindow().Show(this);

    private void OnLogoutClick(object? sender, RoutedEventArgs e)
    {
        var login = new LoginWindow();
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d)
            d.MainWindow = login;
        login.Show();
        Close();
    }
}
