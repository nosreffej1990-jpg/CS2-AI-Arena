using System.IO;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Windows;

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
        Loaded += async (_, _) => { LoadSettings(); await RunDiagnosticsAsync(); };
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

    private async Task RunDiagnosticsAsync()
    {
        bool cs2 = Process.GetProcessesByName("cs2").Length > 0;
        GameStatus.Text = cs2 ? "CS2: PROCESS DETECTED" : "CS2: NOT DETECTED";
        try
        {
            var response = await _http.GetAsync(_settings.OllamaUrl.TrimEnd('/') + "/api/tags");
            if (!response.IsSuccessStatusCode) throw new HttpRequestException();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var found = json.RootElement.GetProperty("models").EnumerateArray()
                .Any(m => m.GetProperty("name").GetString()?.StartsWith(_settings.Model.Split(':')[0], StringComparison.OrdinalIgnoreCase) == true);
            RuntimeStatus.Text = found ? $"LOCAL MODEL: READY ({_settings.Model})" : $"OLLAMA ONLINE: MODEL NOT FOUND ({_settings.Model})";
        }
        catch { RuntimeStatus.Text = "LOCAL MODEL: OLLAMA UNAVAILABLE"; }
        BridgeStatus.Text = "BOT BRIDGE: NOT IMPLEMENTED";
        FooterText.Text = $"DIAGNOSTICS {DateTime.Now:HH:mm:ss} // PROCESS DETECTION IS NOT SERVER CONTROL";
    }

    private async void Diagnostics_Click(object sender, RoutedEventArgs e) => await RunDiagnosticsAsync();

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SettingsWindow(_settings) { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            _settings = dialog.Result;
            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            File.WriteAllText(_settingsPath, JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true }));
            _ = RunDiagnosticsAsync();
        }
    }

    private async void StartArena_Click(object sender, RoutedEventArgs e)
    {
        await RunDiagnosticsAsync();
        MessageBox.Show("Arena indisponível: o controlador de bots para CS2 ainda não foi implementado e validado. Nenhum agente será iniciado em modo simulado.",
            "CS2 AI ARENA", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();
}

public sealed class Settings
{
    public static Settings Default => new();
    public string OllamaUrl { get; set; } = "http://127.0.0.1:11434";
    public string Model { get; set; } = "qwen3:4b";
}
