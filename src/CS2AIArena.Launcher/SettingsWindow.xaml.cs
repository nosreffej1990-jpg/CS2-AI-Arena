using System.Windows;

namespace CS2AIArena.Launcher;

public partial class SettingsWindow : Window
{
    public Settings Result { get; private set; }

    public SettingsWindow(Settings settings)
    {
        InitializeComponent();
        Result = settings;
        UrlBox.Text = settings.OllamaUrl;
        ModelBox.Text = settings.Model;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!Uri.TryCreate(UrlBox.Text.Trim(), UriKind.Absolute, out _) || string.IsNullOrWhiteSpace(ModelBox.Text))
        {
            MessageBox.Show("Informe uma URL válida e o nome do modelo.", "Settings",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        Result = new Settings { OllamaUrl = UrlBox.Text.Trim().TrimEnd('/'), Model = ModelBox.Text.Trim() };
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
