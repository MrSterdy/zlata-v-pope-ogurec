using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Clinic.Models;

namespace Clinic.Windows;

public partial class UserWindow : Window
{
    private List<User> _all = new();

    public UserWindow()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        _all = db.Users.ToList();

        var values = _all.Select(x => (x.Password?.ToString() ?? "")).Distinct().ToList();
        values.Insert(0, "Все");
        FilterBox.ItemsSource = values;
        FilterBox.SelectedIndex = 0;

        Apply();
    }

    private void Apply()
    {
        if (ItemsList == null) return;
        var list = _all.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            var q = SearchBox.Text.ToLower();
            list = list.Where(x => (x.Login ?? "").ToLower().Contains(q));
        }

        if (FilterBox.SelectedIndex > 0 && FilterBox.SelectedItem is string val)
            list = list.Where(x => (x.Password?.ToString() ?? "") == val);

        if (SortBox.SelectedIndex == 1)
            list = list.OrderBy(x => x.Login);
        else if (SortBox.SelectedIndex == 2)
            list = list.OrderByDescending(x => x.Login);

        ItemsList.ItemsSource = list.ToList();
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e) => Apply();
    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e) => Apply();

    private async void OnAddClick(object? sender, RoutedEventArgs e)
    {
        await new UserEditWindow().ShowDialog(this);
        LoadData();
    }

    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (ItemsList.SelectedItem is not User item) return;
        await new UserEditWindow(item).ShowDialog(this);
        LoadData();
    }

    private void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (ItemsList.SelectedItem is not User item) return;
        using var db = new AppDbContext();
        db.Users.Remove(item);
        db.SaveChanges();
        LoadData();
    }
}
