using Avalonia.Controls;

namespace Pr3
{
    public partial class MainWindow : Window
    {
        private Interface1Page Interface1 = new();
        private Interface2Page Interface2 = new();
        private Interface3Page Interface3 = new();
        public MainWindow()
        {
            InitializeComponent();
            MainContentControl.Content = Interface1;
        }

        private void Interface1_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            MainContentControl.Content = Interface1;
        }

        private void Interface2_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            MainContentControl.Content = Interface2;
        }

        private void Interface3_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            MainContentControl.Content = Interface3;
        }
    }
}