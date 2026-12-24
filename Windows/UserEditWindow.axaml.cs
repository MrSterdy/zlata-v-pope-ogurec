using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Clinic.Models;

namespace Clinic.Windows;

public partial class UserEditWindow : Window
{
    private readonly User? _item;

    public UserEditWindow() : this(null) { }

    public UserEditWindow(User? item)
    {
        _item = item;
        InitializeComponent();

        if (_item != null)
        {
            LoginBox.Text = _item.Login;
            PasswordBox.Text = _item.Password;
            FullNameBox.Text = _item.FullName;
        }
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            using var db = new AppDbContext();
            var entity = _item ?? new User();

            entity.Login = LoginBox.Text ?? "";
            entity.Password = PasswordBox.Text ?? "";
            entity.FullName = FullNameBox.Text ?? "";

            if (_item == null) db.Users.Add(entity);
            else db.Users.Update(entity);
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
