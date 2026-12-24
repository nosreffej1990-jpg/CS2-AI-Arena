using System.IO;
using System.Windows;

namespace CS2AIArena.Launcher;

public partial class IntegrationsWindow : Window
{
    private readonly string _cs2Root;
    private BotIntegrationManager? _manager;

    public IntegrationsWindow(string cs2Root)
    {
        InitializeComponent();
        _cs2Root = cs2Root;
        TargetText.Text = $"Destino: {System.IO.Path.Combine(cs2Root, "game", "csgo", "addons")}";
        if (Directory.Exists(cs2Root)) _manager = new BotIntegrationManager(cs2Root);
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        if (_manager is null)
        {
            ControllerStatus.Text = "STATUS: CONFIGURE A PASTA DO CS2";
            SmarterStatus.Text = "STATUS: CONFIGURE A PASTA DO CS2";
            return;
        }
        var status = _manager.GetStatus();
        ControllerStatus.Text = status.Controller
            ? "STATUS: ARQUIVOS DO CONTROLLER DETECTADOS"
            : "STATUS: CONTROLLER NÃO DETECTADO";
        SmarterStatus.Text = status.Api && status.SmarterBot
            ? "STATUS: API E PLUGIN DETECTADOS"
            : "STATUS: API OU PLUGIN NÃO DETECTADO";
    }

    private void Verify_Click(object sender, RoutedEventArgs e) => RefreshStatus();

    private async void Install_Click(object sender, RoutedEventArgs e)
    {
        if (_manager is null)
        {
            MessageBox.Show("Configure primeiro a pasta de instalação do CS2.", "Integrações",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (System.Diagnostics.Process.GetProcessesByName("cs2").Length > 0)
        {
            MessageBox.Show("Feche o CS2 antes de instalar os plugins. Nenhum arquivo foi alterado.", "CS2 em execução", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var confirm = MessageBox.Show(
            "Serão baixados os pacotes oficiais Bot Controller v0.10.3 e CS2 Smarter Bot v1.10.6. Os arquivos serão instalados em game/csgo/addons. Arquivos substituídos terão backup. O CS2 deve estar fechado. Deseja continuar?",
            "Confirmar instalação", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes) return;

        InstallButton.IsEnabled = false;
        Activity.IsIndeterminate = true;
        try
        {
            var progress = new Progress<string>(message => ProgressText.Text = message);
            await _manager.InstallAsync(progress);
            RefreshStatus();
            MessageBox.Show("Pacotes instalados e validados por SHA-256. Reinicie o CS2/servidor para carregar os plugins. A presença dos arquivos ainda não comprova que o runtime os carregou.",
                "Instalação concluída", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ProgressText.Text = "Falha na instalação.";
            MessageBox.Show($"A instalação falhou e o launcher tentou reverter os arquivos alterados.\n\n{ex.Message}",
                "Falha na integração", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            Activity.IsIndeterminate = false;
            InstallButton.IsEnabled = true;
        }
    }

    private void Restore_Click(object sender, RoutedEventArgs e)
    {
        if (_manager is null) return;
        if (System.Diagnostics.Process.GetProcessesByName("cs2").Length > 0)
        {
            MessageBox.Show("Feche o CS2 antes de restaurar os arquivos.", "CS2 em execução", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (MessageBox.Show("Remover os arquivos gerenciados e restaurar as versões anteriores dos arquivos substituídos?",
            "Restaurar backup", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try
        {
            _manager.Restore();
            ProgressText.Text = "Restauração concluída.";
            RefreshStatus();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Falha na restauração", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}