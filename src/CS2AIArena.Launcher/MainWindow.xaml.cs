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
        Closed += (_, _) => _http.Dispose();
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
        GameStatus.Text = cs2 ? "CS2: PROCESSO DETECTADO" : "CS2: NÃO DETECTADO";
        try
        {
            var response = await _http.GetAsync(_settings.OllamaUrl.TrimEnd('/') + "/api/tags");
            response.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var found = json.RootElement.GetProperty("models").EnumerateArray()
                .Any(m => m.GetProperty("name").GetString()?.StartsWith(_settings.Model.Split(':')[0], StringComparison.OrdinalIgnoreCase) == true);
            RuntimeStatus.Text = found ? $"IA LOCAL: MODELO PRONTO ({_settings.Model})" : $"OLLAMA ONLINE: MODELO NÃO ENCONTRADO";
        }
        catch { RuntimeStatus.Text = "IA LOCAL: OLLAMA INDISPONÍVEL"; }
        BridgeStatus.Text = "INTEGRAÇÃO CS2: PENDENTE";
        FooterText.Text = $"ÚLTIMA VERIFICAÇÃO {DateTime.Now:HH:mm:ss} // PROCESSO CS2 NÃO SIGNIFICA CONTROLE DE BOTS";
    }

    private void Home_Click(object sender, RoutedEventArgs e)
    {
        FooterText.Text = "TELA INICIAL // CS2 AI ARENA";
    }

    private async void Diagnostics_Click(object sender, RoutedEventArgs e)
    {
        await RunDiagnosticsAsync();
        MessageBox.Show(
            $"{RuntimeStatus.Text}\n{GameStatus.Text}\n{BridgeStatus.Text}\n\nA detecção do processo CS2 não confirma conexão com uma partida nem permite controlar bots.",
            "Diagnóstico do sistema", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Statistics_Click(object sender, RoutedEventArgs e)
    {
        new StatisticsWindow { Owner = this }.ShowDialog();
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        new AboutWindow { Owner = this }.ShowDialog();
    }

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
        MessageBox.Show(
            "A verificação foi concluída. O launcher ainda não iniciará uma partida porque a integração de controle dos bots com CS2 não foi implementada nem validada. Nenhum agente será iniciado em modo simulado.",
            "Arena ainda indisponível", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();
}

public sealed class Settings
{
    public static Settings Default => new();
    public string OllamaUrl { get; set; } = "http://127.0.0.1:11434";
    public string Model { get; set; } = "qwen3:4b";
}