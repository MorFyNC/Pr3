using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.Collections.Generic;

namespace Pr3;

public partial class Interface1Page : UserControl
{
    public Interface1Page()
    {
        InitializeComponent();

        CardsControl.ItemsSource = new List<Card>
            {
                new Card("Карточка 1", "Описание первой карточки"),
                new Card("Карточка 2", "Описание второй карточки"),
                new Card("Карточка 3", "Описание третьей карточки"),
                new Card("Карточка 4", "Описание четвертой карточки"),
                new Card("Карточка 5", "Описание пятой карточки"),
                new Card("Карточка 6", "Описание шестой карточки")
            };
    }
}

public class Card
{
    public string Title { get; set; }
    public string Description { get; set; }

    public Card(string title, string description)
    {
        Title = title;
        Description = description;
    }
}