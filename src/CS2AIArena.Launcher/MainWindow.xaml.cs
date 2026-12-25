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
        catch { _settings = Settings.Default; }
    }

    private Task RunDiagnosticsAsync()
    {
        bool cs2Running = Process.GetProcessesByName("cs2").Length > 0;
        bool steamRunning = Process.GetProcessesByName("steam").Length > 0;
        bool gamePathValid = !string.IsNullOrWhiteSpace(_settings.Cs2InstallPath)
            && Directory.Exists(_settings.Cs2InstallPath)
            && (File.Exists(Path.Combine(_settings.Cs2InstallPath, "game", "bin", "win64", "cs2.exe"))
                || File.Exists(Path.Combine(_settings.Cs2InstallPath, "cs2.exe")));
        bool panelConfigured = !string.IsNullOrWhiteSpace(_settings.BotImproverPanelPath)
            && File.Exists(_settings.BotImproverPanelPath);
        var integration = gamePathValid
            ? new BotIntegrationManager(_settings.Cs2InstallPath)
            : null;
        var pluginStatus = integration?.GetStatus() ?? (Controller: false, Api: false, SmarterBot: false);
        var prerequisites = integration?.GetPrerequisiteStatus() ?? (Metamod: false, CounterStrikeSharp: false, VisualCpp: false);
        bool baseDetected = prerequisites.Metamod && prerequisites.CounterStrikeSharp;
        bool filesDetected = pluginStatus.Controller && pluginStatus.Api && pluginStatus.SmarterBot && baseDetected;

        GameStatus.Text = cs2Running ? "CS2  •  EM EXECUÇÃO" : "CS2  •  NÃO DETECTADO";
        SteamStatus.Text = steamRunning ? "STEAM  •  EM EXECUÇÃO" : "STEAM  •  NÃO DETECTADA";
        RuntimeStatus.Text = gamePathValid ? "PASTA DO CS2: CONFIGURADA" : "PASTA DO CS2: NÃO CONFIGURADA";
        BridgeStatus.Text = panelConfigured ? "PANEL.EXE  •  DETECTADO" : "BOT IMPROVER  •  NÃO CONFIGURADO";
        BotImproverBadge.Text = filesDetected
            ? "ARQUIVOS DOS PLUGINS DETECTADOS"
            : "INTEGRAÇÃO AINDA NÃO CONFIRMADA";
        BotImproverBadge.Foreground = filesDetected
            ? System.Windows.Media.Brushes.LightGreen
            : System.Windows.Media.Brushes.Orange;
        SystemStatus.Text = filesDetected
            ? "Arquivos da integração encontrados"
            : "Integração não confirmada";
        StatusIndicator.Fill = filesDetected
            ? System.Windows.Media.Brushes.LightGreen
            : System.Windows.Media.Brushes.Orange;
        SystemStatus.Foreground = filesDetected
            ? System.Windows.Media.Brushes.LightGreen
            : System.Windows.Media.Brushes.Orange;
        StatusDetail.Text = !gamePathValid
            ? "Configure uma raiz compatível do CS2 para verificar os plugins."
            : filesDetected
                ? $"Metamod/CSS: {(baseDetected ? "detectados" : "não detectados")} • arquivos dos plugins encontrados; carregamento em runtime ainda não verificado."
                : "Arquivos de um ou mais plugins não encontrados. A presença do Panel.exe é uma verificação separada.";
        FooterStatus.Text = "MODO DE USO: PARTIDAS OFFLINE E SERVIDORES PRIVADOS";
        return Task.CompletedTask;
    }

    private void Home_Click(object sender, RoutedEventArgs e) => _ = RunDiagnosticsAsync();
    private void Statistics_Click(object sender, RoutedEventArgs e) => new StatisticsWindow { Owner = this }.ShowDialog();

    private void Integrations_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_settings.Cs2InstallPath) || !Directory.Exists(_settings.Cs2InstallPath))
        {
            MessageBox.Show("Configure primeiro a pasta de instalação do CS2 em Configurações.",
                "Integrações", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        new IntegrationsWindow(_settings.Cs2InstallPath) { Owner = this }.ShowDialog();
    }

    private async void Diagnostics_Click(object sender, RoutedEventArgs e)
    {
        await RunDiagnosticsAsync();
        MessageBox.Show(
            $"{RuntimeStatus.Text}\n{SteamStatus.Text}\n{GameStatus.Text}\n{BridgeStatus.Text}\n\nA presença do Panel.exe não confirma que os arquivos do mod estejam instalados ou ativos. O modo Bot deve ser selecionado no painel oficial do Bot Improver.",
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

    private void About_Click(object sender, RoutedEventArgs e) => new AboutWindow { Owner = this }.ShowDialog();

    private async void StartArena_Click(object sender, RoutedEventArgs e)
    {
        await RunDiagnosticsAsync();
        if (Process.GetProcessesByName("cs2").Length > 0)
        {
            MessageBox.Show(
                "O Counter-Strike 2 já está em execução. Feche o jogo antes de abrir ou configurar o painel do Bot Improver.",
                "CS2 detectado", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (string.IsNullOrWhiteSpace(_settings.BotImproverPanelPath)
            || !File.Exists(_settings.BotImproverPanelPath))
        {
            MessageBox.Show(
                "O Panel.exe do Bot Improver ainda não foi configurado. Abra Configurações e selecione o executável oficial. O launcher não vai iniciar o CS2 em modo normal por engano.",
                "Bot Improver não configurado", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo(_settings.BotImproverPanelPath)
            {
                WorkingDirectory = Path.GetDirectoryName(_settings.BotImproverPanelPath)!,
                UseShellExecute = true
            });
            MessageBox.Show(
                "O painel externo do Bot Improver foi aberto. O launcher não iniciou o CS2 nem confirmou que os plugins estejam carregados. Selecione Bot Mode e use Launch CS2 no painel. Utilize somente partidas offline ou servidores privados próprios.",
                "Painel aberto", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Não foi possível abrir o Bot Improver.\n{ex.Message}",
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
    public string BotImproverPanelPath { get; set; } = "";
}