using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace CS2AIArena.Launcher;

public partial class SettingsWindow : Window
{
    public Settings Result { get; private set; }

    public SettingsWindow(Settings settings)
    {
        InitializeComponent();
        Result = settings;
        PathBox.Text = settings.Cs2InstallPath;
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var picker = new OpenFileDialog
        {
            Title = "Selecione cs2.exe",
            Filter = "Counter-Strike 2 (cs2.exe)|cs2.exe",
            CheckFileExists = true
        };

        if (picker.ShowDialog(this) != true) return;

        var directory = new DirectoryInfo(Path.GetDirectoryName(picker.FileName)!);
        if (directory.Name.Equals("win64", StringComparison.OrdinalIgnoreCase)
            && directory.Parent?.Name.Equals("bin", StringComparison.OrdinalIgnoreCase) == true
            && directory.Parent.Parent?.Name.Equals("game", StringComparison.OrdinalIgnoreCase) == true)
        {
            PathBox.Text = directory.Parent.Parent.Parent?.FullName ?? directory.FullName;
        }
        else
        {
            PathBox.Text = directory.FullName;
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string path = PathBox.Text.Trim();
        if (!string.IsNullOrWhiteSpace(path) && !Directory.Exists(path))
        {
            MessageBox.Show("A pasta informada não existe.", "Configurações",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Result = new Settings { Cs2InstallPath = path };
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}