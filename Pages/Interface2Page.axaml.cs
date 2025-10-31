using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.Collections.Generic;

namespace Pr3;

public partial class Interface2Page : UserControl
{
    public List<User> Users { get; set; }
    public Interface2Page()
    {
        InitializeComponent();

        Users = new List<User>
            {
                new User { Id = 1, Name = "Иван", Email = "ivan@example.com" },
                new User { Id = 2, Name = "Мария", Email = "maria@example.com" },
                new User { Id = 3, Name = "Алексей", Email = "alex@example.com" }
            };

        UsersGrid.ItemsSource = Users;
    }

    private void Edit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is User user)
        {
            return;
        }
    }

    private void Delete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is User user)
        {
            return;
        }
    }
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
