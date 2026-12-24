using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace CS2AIArena.Launcher;

public partial class MainWindow : Window
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(2) };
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
        Closed += (_, _) => _http.Dispose();
    }

    private void LoadHeroArtwork()
    {
        // The distributable source bundle includes this cropped image from the user's approved visual reference.
        // If it is absent (for example, a clean Git clone), the dark gradient remains as a safe fallback.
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

    private async Task RunDiagnosticsAsync()
    {
        bool cs2 = Process.GetProcessesByName("cs2").Length > 0;
        bool steam = Process.GetProcessesByName("steam").Length > 0;

        GameStatus.Text = cs2 ? "CS2  •  PROCESSO DETECTADO" : "CS2  •  NÃO DETECTADO";
        SteamStatus.Text = steam ? "STEAM  •  EM EXECUÇÃO" : "STEAM  •  NÃO DETECTADA";

        bool ollamaOnline = false;
        bool modelFound = false;
        try
        {
            using var response = await _http.GetAsync(_settings.OllamaUrl.TrimEnd('/') + "/api/tags");
            response.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            ollamaOnline = true;
            modelFound = json.RootElement.GetProperty("models").EnumerateArray()
                .Any(m => m.GetProperty("name").GetString()?.StartsWith(
                    _settings.Model.Split(':')[0], StringComparison.OrdinalIgnoreCase) == true);
        }
        catch
        {
            // Ollama is optional during the visual/launcher milestone.
        }

        RuntimeStatus.Text = modelFound ? $"IA LOCAL PRONTA ({_settings.Model})" :
            ollamaOnline ? "OLLAMA ONLINE • MODELO AUSENTE" : "IA LOCAL NÃO CONECTADA";
        SystemStatus.Text = cs2 ? "CS2 detectado" : "Sistema pronto";
        StatusDetail.Text = cs2
            ? "Jogo aberto. Integração de bots ainda em validação."
            : "Launcher operacional • aguardando Counter-Strike 2.";
        BridgeStatus.Text = "BOT BRIDGE  •  PENDENTE";
        FooterStatus.Text = $"{RuntimeStatus.Text}  •  BRIDGE: NÃO VALIDADA  •  {DateTime.Now:HH:mm:ss}";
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
            $"{RuntimeStatus.Text}\n{SteamStatus.Text}\n{GameStatus.Text}\n{BridgeStatus.Text}\n\nDetectar o processo do jogo não significa que o launcher já controla bots.",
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
                "O Counter-Strike 2 já está em execução. A integração para configurar e controlar bots melhorados ainda está em desenvolvimento; nenhuma partida será simulada.",
                "CS2 detectado", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo("steam://rungameid/730") { UseShellExecute = true });
            MessageBox.Show(
                "Solicitei à Steam que abra o Counter-Strike 2. A criação de partida e a ativação dos aprimoramentos serão habilitadas após a validação da integração.",
                "Abrindo CS2", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Não foi possível abrir o CS2 pela Steam.\n{ex.Message}",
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
    public string OllamaUrl { get; set; } = "http://127.0.0.1:11434";
    public string Model { get; set; } = "qwen3:4b";
}