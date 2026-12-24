using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Clinic.Models;

namespace Clinic;

public partial class LoginWindow : Window
{
    public LoginWindow() => InitializeComponent();

    private void OnLoginClick(object? sender, RoutedEventArgs e)
    {
        using var db = new AppDbContext();
        var user = db.Users.FirstOrDefault(u =>
            u.Login == LoginBox.Text && u.Password == PasswordBox.Text);

        if (user == null)
        {
            ErrorText.Text = "Неверный логин или пароль";
            return;
        }

        var main = new MainWindow();
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d)
            d.MainWindow = main;
        main.Show();
        Close();
    }
}
