using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pr3;

public partial class Interface3Page : UserControl
{
    private List<UserCard> allCards;
    private int currentPage = 1;
    private const int itemsPerPage = 3;
    private int totalPages;

    public Interface3Page()
    {
        InitializeComponent();

        allCards = new List<UserCard>
        {
            new UserCard("Item1", "Description1", "avares://Pr3/Images/img1.png"),
            new UserCard("Item2", "Description2", "avares://Pr3/Images/img2.png"),
            new UserCard("Item3", "Description3", "avares://Pr3/Images/img3.png"),
            new UserCard("Item4", "Description4", "avares://Pr3/Images/img4.png"),
            new UserCard("Item5", "Description5", "avares://Pr3/Images/img1.png"),
            new UserCard("Item6", "Description6", "avares://Pr3/Images/img2.png"),
            new UserCard("Item7", "Description7", "avares://Pr3/Images/img3.png"),
            new UserCard("Item8", "Description8", "avares://Pr3/Images/img4.png"),
            new UserCard("Item9", "Description9", "avares://Pr3/Images/img1.png"),
            new UserCard("Item10", "Description10", "avares://Pr3/Images/img2.png"),
            new UserCard("Item11", "Description11", "avares://Pr3/Images/img3.png"),
            new UserCard("Item12", "Description12", "avares://Pr3/Images/img4.png"),
            new UserCard("Item13", "Description13", "avares://Pr3/Images/img1.png"),
        };

        totalPages = (int)System.Math.Ceiling((double)allCards.Count / itemsPerPage);
        LoadPage();
    }

    private void LoadPage()
    {
        var pageItems = allCards.Skip((currentPage - 1) * itemsPerPage).Take(itemsPerPage).ToList();
        CardsControl.ItemsSource = pageItems;
        PageInfo.Text = $"Страница {currentPage} из {totalPages}";

        PrevButton.IsEnabled = currentPage > 1;
        NextButton.IsEnabled = currentPage < totalPages;
    }

    private void PrevButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (currentPage > 1)
        {
            currentPage--;
            LoadPage();
        }
    }

    private void NextButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (currentPage < totalPages)
        {
            currentPage++;
            LoadPage();
        }
    }
}

public class UserCard
{
    public string Title { get; set; }
    public string Description { get; set; }
    public Bitmap Image { get; set; }

    public UserCard(string title, string description, string image)
    {
        Title = title;
        Description = description;
        var uri = new Uri(image);
        Image = new Bitmap(AssetLoader.Open(uri));
    }
}