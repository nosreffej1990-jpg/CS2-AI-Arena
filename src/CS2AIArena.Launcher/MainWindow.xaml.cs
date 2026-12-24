using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace CS2AIArena.Launcher;

public partial class MainWindow : Window
{
    private readonly string _settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CS2AIArena", "settings.json");
    private Settings _settings = Settings.Default;

    public MainWindow()
    {
        InitializeComponent();
        LoadSettings();
        LoadHeroArtwork();
        Loaded += async (_, _) => await RunDiagnosticsAsync();
    }

    private void LoadHeroArtwork()
    {
        var imagePath = Path.Combine(AppContext.BaseDirectory, "Assets", "launcher-hero.webp");
        if (!File.Exists(imagePath)) return;

        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.EndInit();
        bitmap.Freeze();
        HeroImage.Source = bitmap;
    }

    private void LoadSettings()
    {
        try
        {
            if (File.Exists(_settingsPath))
                _settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(_settingsPath)) ?? Settings.Default;
        }
        catch
        {
            _settings = Settings.Default;
        }
    }

    private Task RunDiagnosticsAsync()
    {
        bool cs2Running = Process.GetProcessesByName("cs2").Length > 0;
        bool steamRunning = Process.GetProcessesByName("steam").Length > 0;
        bool gamePathValid = !string.IsNullOrWhiteSpace(_settings.Cs2InstallPath)
            && Directory.Exists(_settings.Cs2InstallPath)
            && (File.Exists(Path.Combine(_settings.Cs2InstallPath, "game", "bin", "win64", "cs2.exe"))
                || File.Exists(Path.Combine(_settings.Cs2InstallPath, "cs2.exe")));

        GameStatus.Text = cs2Running ? "CS2  •  EM EXECUÇÃO" : "CS2  •  NÃO DETECTADO";
        SteamStatus.Text = steamRunning ? "STEAM  •  EM EXECUÇÃO" : "STEAM  •  NÃO DETECTADA";
        RuntimeStatus.Text = gamePathValid ? "PASTA DO CS2: CONFIGURADA" : "PASTA DO CS2: NÃO CONFIGURADA";
        BridgeStatus.Text = "BOT IMPROVER  •  A VALIDAR";
        SystemStatus.Text = cs2Running ? "CS2 detectado" : "Sistema pronto";
        StatusDetail.Text = gamePathValid
            ? "Launcher pronto • integração de bots ainda precisa ser validada."
            : "Configure a pasta de instalação do CS2 para continuar.";
        FooterStatus.Text = "INTEGRAÇÃO DE BOTS: NÃO VALIDADA • USO OFFLINE/PRIVADO";
        return Task.CompletedTask;
    }

    private void Home_Click(object sender, RoutedEventArgs e)
    {
        SystemStatus.Text = "Sistema pronto";
        StatusDetail.Text = "Painel principal do CS2 AI ARENA.";
    }

    private void Statistics_Click(object sender, RoutedEventArgs e)
    {
        new StatisticsWindow { Owner = this }.ShowDialog();
    }

    private async void Diagnostics_Click(object sender, RoutedEventArgs e)
    {
        await RunDiagnosticsAsync();
        MessageBox.Show(
            $"{RuntimeStatus.Text}\n{SteamStatus.Text}\n{GameStatus.Text}\n{BridgeStatus.Text}\n\nA detecção do jogo não significa que os bots já estejam aprimorados. A integração será habilitada somente após validar os arquivos e a versão do CS2.",
            "Diagnóstico do sistema", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SettingsWindow(_settings) { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            _settings = dialog.Result;
            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            File.WriteAllText(_settingsPath, JsonSerializer.Serialize(
                _settings, new JsonSerializerOptions { WriteIndented = true }));
            _ = RunDiagnosticsAsync();
        }
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        new AboutWindow { Owner = this }.ShowDialog();
    }

    private async void StartArena_Click(object sender, RoutedEventArgs e)
    {
        await RunDiagnosticsAsync();

        if (Process.GetProcessesByName("cs2").Length > 0)
        {
            MessageBox.Show(
                "O Counter-Strike 2 já está em execução. A integração do Bot Improver ainda não foi validada por este launcher; nenhuma alteração será aplicada ao jogo.",
                "CS2 detectado", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            string cs2Exe = Path.Combine(_settings.Cs2InstallPath, "game", "bin", "win64", "cs2.exe");
            if (File.Exists(cs2Exe))
                Process.Start(new ProcessStartInfo(cs2Exe) { WorkingDirectory = Path.GetDirectoryName(cs2Exe)! });
            else
                Process.Start(new ProcessStartInfo("steam://rungameid/730") { UseShellExecute = true });

            MessageBox.Show(
                "Solicitei à Steam que abra o Counter-Strike 2. A instalação e ativação do Bot Improver ainda serão feitas em uma etapa separada, com backup e validação.",
                "Abrindo CS2", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Não foi possível abrir o CS2.\n{ex.Message}",
                "Falha ao iniciar", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

public sealed class Settings
{
    public static Settings Default => new();
    public string Cs2InstallPath { get; set; } = "";
}
