using System.Windows;

namespace CS2AIArena.Launcher;

public partial class StatisticsWindow : Window
{
    public StatisticsWindow() => InitializeComponent();

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}