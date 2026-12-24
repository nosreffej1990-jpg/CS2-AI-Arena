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
        PanelPathBox.Text = settings.BotImproverPanelPath;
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
            PathBox.Text = directory.Parent.Parent.Parent?.FullName ?? directory.FullName;
        else
            PathBox.Text = directory.FullName;
    }

    private void BrowsePanel_Click(object sender, RoutedEventArgs e)
    {
        var picker = new OpenFileDialog
        {
            Title = "Selecione o Panel.exe do Bot Improver",
            Filter = "Bot Improver Panel (Panel.exe)|Panel.exe",
            CheckFileExists = true
        };
        if (picker.ShowDialog(this) == true) PanelPathBox.Text = picker.FileName;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string path = PathBox.Text.Trim();
        string panelPath = PanelPathBox.Text.Trim();
        if (!string.IsNullOrWhiteSpace(path))
        {
            bool containsCs2 = Directory.Exists(path)
                && (File.Exists(Path.Combine(path, "game", "bin", "win64", "cs2.exe"))
                    || File.Exists(Path.Combine(path, "cs2.exe")));
            if (!containsCs2)
            {
                MessageBox.Show("A pasta selecionada não contém uma instalação reconhecível do CS2 (cs2.exe). Selecione a pasta raiz correta do jogo.",
                    "Configurações", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }
        if (!string.IsNullOrWhiteSpace(panelPath)
            && (!File.Exists(panelPath)
                || !string.Equals(Path.GetFileName(panelPath), "Panel.exe", StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Selecione um arquivo Panel.exe válido.", "Configurações",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        Result = new Settings { Cs2InstallPath = path, BotImproverPanelPath = panelPath };
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}