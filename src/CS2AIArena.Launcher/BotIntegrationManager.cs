using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Diagnostics;

namespace CS2AIArena.Launcher;

public sealed class BotIntegrationManager
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(3) };
    private readonly string _cs2Root;
    private readonly string _stateRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CS2AIArena", "Integrations");
    private readonly string _csgoRoot;

    private sealed record PackageSpec(string Name, string Url, string Sha256, bool IsPlugin);
    private sealed record InstallState(string Version, DateTime InstalledAt, List<string> InstalledFiles,
        Dictionary<string, string> Backups);

    private static readonly PackageSpec[] Packages =
    [
        new("Metamod Source 2.0.0 build 1494 Windows", "https://github.com/alliedmodders/metamod-source/releases/download/2.0.0.1494/mmsource-2.0.0-git1494-windows.zip",
            "ee8d163a67aa17b524f50b3b747d65865ca3337bd1d08ea14634e4556ca13f10", false),
        new("CounterStrikeSharp 1.0.381 Windows with runtime", "https://github.com/roflmuffin/CounterStrikeSharp/releases/download/v1.0.381/counterstrikesharp-with-runtime-windows-1.0.381.zip",
            "df2167c937686b7f7e9612924f5ecf669be33a666dd7e4c690be6954d40944ac", false),
        new("Bot Controller Metamod Windows", "https://github.com/XBribo/CS2-Bot-Controller/releases/download/v0.10.3/BotController-MM-windows-0.10.3.zip",
            "7c09a5301ce02d153b800d9caf1a588378eb7d2b00949d44dca82137bb0c20e8", false),
        new("Bot Controller CounterStrikeSharp API", "https://github.com/XBribo/CS2-Bot-Controller/releases/download/v0.10.3/BotController-CSS-API-0.10.3.zip",
            "49d47a7311e5389d1c54e42d1ad59ac453a023d28528083f4f47a9f228f4f6ea", false),
        new("CS2 Smarter Bot", "https://github.com/ed0ard/CS2-Smarter-Bot/releases/download/v1.10.6/BotState.zip",
            "db2775d9f0155db50a1ad3fd0f401751757f82c9c2a37df7c2f22c8d94149b5c", true)
    ];

    public BotIntegrationManager(string cs2Root)
    {
        _cs2Root = Path.GetFullPath(cs2Root);
        _csgoRoot = Path.Combine(_cs2Root, "game", "csgo");
    }

    public string TargetPath => _csgoRoot;
    public string StatePath => _stateRoot;

    public (bool Controller, bool Api, bool SmarterBot) GetStatus()
    {
        string addons = Path.Combine(_csgoRoot, "addons");
        if (!Directory.Exists(addons)) return (false, false, false);
        bool Has(string file) => Directory.EnumerateFiles(addons, file, SearchOption.AllDirectories).Any();
        return (
            Has("BotController.dll") && File.Exists(Path.Combine(addons, "metamod", "BotController.vdf")),
            Has("BotControllerApi.dll"),
            Has("BotState.dll"));
    }


    public (bool Metamod, bool CounterStrikeSharp, bool VisualCpp) GetPrerequisiteStatus()
    {
        string addons = Path.Combine(_csgoRoot, "addons");
        bool metamod = Directory.Exists(Path.Combine(addons, "metamod")) &&
            File.Exists(Path.Combine(addons, "metamod.vdf"));
        bool css = Directory.Exists(Path.Combine(addons, "counterstrikesharp")) &&
            File.Exists(Path.Combine(addons, "metamod", "counterstrikesharp.vdf"));
        bool vcRuntime = false;
        try
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64");
            vcRuntime = Convert.ToInt32(key?.GetValue("Installed") ?? 0) == 1;
        }
        catch { }
        return (metamod, css, vcRuntime);
    }

    public async Task InstallAsync(IProgress<string>? progress, CancellationToken cancellationToken = default)
    {
        if (Process.GetProcessesByName("cs2").Length > 0)
            throw new InvalidOperationException("Feche o CS2 antes de instalar ou restaurar as integrações.");
        if (!File.Exists(Path.Combine(_cs2Root, "game", "bin", "win64", "cs2.exe"))
            && !File.Exists(Path.Combine(_cs2Root, "cs2.exe")))
            throw new InvalidOperationException("A pasta selecionada não contém uma instalação reconhecível do CS2.");
        if (File.Exists(Path.Combine(_stateRoot, "install-state.json")))
            throw new InvalidOperationException("Já existe uma integração gerenciada. Restaure a instalação atual antes de executar uma nova instalação.");
        Directory.CreateDirectory(_csgoRoot);
        Directory.CreateDirectory(_stateRoot);

        string staging = Path.Combine(Path.GetTempPath(), "CS2AIArena-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        var installed = new List<string>();
        var backups = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var package in Packages)
            {
                cancellationToken.ThrowIfCancellationRequested();
                progress?.Report($"Baixando {package.Name}...");
                string zipPath = Path.Combine(staging, package.Name.Replace(' ', '-') + ".zip");
                using (var response = await Http.GetAsync(package.Url, HttpCompletionOption.ResponseHeadersRead, cancellationToken))
                {
                    response.EnsureSuccessStatusCode();
                    await using var source = await response.Content.ReadAsStreamAsync(cancellationToken);
                    await using var target = File.Create(zipPath);
                    await source.CopyToAsync(target, cancellationToken);
                }

                progress?.Report($"Validando SHA-256: {package.Name}...");
                string hash;
                await using (var stream = File.OpenRead(zipPath))
                    hash = Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken)).ToLowerInvariant();
                if (!CryptographicOperations.FixedTimeEquals(
                    Convert.FromHexString(hash), Convert.FromHexString(package.Sha256)))
                    throw new InvalidDataException($"O hash de {package.Name} não corresponde ao release oficial. Instalação cancelada.");

                progress?.Report($"Instalando {package.Name}...");
                using var archive = ZipFile.OpenRead(zipPath);
                foreach (var entry in archive.Entries)
                {
                    if (string.IsNullOrWhiteSpace(entry.Name)) continue;
                    string relative = entry.FullName.Replace('\\', '/').TrimStart('/');
                    if (relative.Split('/').Any(part => part == ".."))
                        throw new InvalidDataException($"Caminho inseguro no pacote: {entry.FullName}");

                    string destination;
                    int addonsIndex = relative.IndexOf("addons/", StringComparison.OrdinalIgnoreCase);
                    if (addonsIndex >= 0)
                        destination = Path.Combine(_csgoRoot, relative[addonsIndex..].Replace('/', Path.DirectorySeparatorChar));
                    else if (package.IsPlugin)
                    {
                        string pluginRelative = relative;
                        if (pluginRelative.StartsWith("BotState/", StringComparison.OrdinalIgnoreCase))
                            pluginRelative = pluginRelative["BotState/".Length..];
                        destination = Path.Combine(_csgoRoot, "addons", "counterstrikesharp", "plugins", "BotState",
                            pluginRelative.Replace('/', Path.DirectorySeparatorChar));
                    }
                    else
                        throw new InvalidDataException($"Estrutura inesperada no pacote {package.Name}: {entry.FullName}");

                    string full = Path.GetFullPath(destination);
                    string root = Path.GetFullPath(_csgoRoot) + Path.DirectorySeparatorChar;
                    if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("O pacote tentou gravar fora da pasta do CS2.");

                    Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                    if (File.Exists(full) && !backups.ContainsKey(full))
                    {
                        string backup = Path.Combine(_stateRoot, "backups", DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"),
                            Path.GetRelativePath(_csgoRoot, full));
                        Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
                        File.Copy(full, backup, true);
                        backups[full] = backup;
                    }
                    // Register the destination before writing: a failed/partial copy must be rolled back.
                    if (!installed.Contains(full, StringComparer.OrdinalIgnoreCase)) installed.Add(full);
                    using var input = entry.Open();
                    using var output = File.Create(full);
                    await input.CopyToAsync(output, cancellationToken);
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            progress?.Report("Ativando Metamod no gameinfo.gi...");
            string gameInfo = Path.Combine(_csgoRoot, "gameinfo.gi");
            if (!File.Exists(gameInfo))
                throw new FileNotFoundException("gameinfo.gi não foi encontrado. A ativação foi cancelada.", gameInfo);
            string originalGameInfo = File.ReadAllText(gameInfo);
            const string metamodSearchPath = "Game csgo/addons/metamod";
            if (!Regex.IsMatch(originalGameInfo, @"(?m)^\s*Game\s+csgo/addons/metamod\s*$", RegexOptions.IgnoreCase))
            {
                string updatedGameInfo;
                var lowViolence = Regex.Match(originalGameInfo, @"(?m)^(?<line>\s*Game_LowViolence\s+[^\r\n]+)$");
                if (lowViolence.Success)
                    updatedGameInfo = originalGameInfo.Insert(lowViolence.Index + lowViolence.Length, Environment.NewLine + "            " + metamodSearchPath);
                else
                {
                    var searchPaths = Regex.Match(originalGameInfo, @"(?is)(SearchPaths\s*\{)");
                    if (!searchPaths.Success)
                        throw new InvalidDataException("Não foi possível localizar SearchPaths em gameinfo.gi.");
                    updatedGameInfo = originalGameInfo.Insert(searchPaths.Index + searchPaths.Length, Environment.NewLine + "            " + metamodSearchPath);
                }
                string backup = Path.Combine(_stateRoot, "backups", DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"), "gameinfo.gi");
                Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
                File.Copy(gameInfo, backup, true);
                backups[gameInfo] = backup;
                // Register before writing so a partial write is also covered by rollback.
                if (!installed.Contains(gameInfo, StringComparer.OrdinalIgnoreCase)) installed.Add(gameInfo);
                File.WriteAllText(gameInfo, updatedGameInfo, new UTF8Encoding(false));
            }

            var state = new InstallState("Metamod 2.0.0.1494 + CounterStrikeSharp 1.0.381 + BotController 0.10.3 + SmarterBot 1.10.6",
                DateTime.UtcNow, installed, backups);
            File.WriteAllText(Path.Combine(_stateRoot, "install-state.json"),
                JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true }));
            progress?.Report("Instalação concluída. Reinicie o servidor/jogo para carregar os plugins.");
        }
        catch
        {
            foreach (string file in installed.AsEnumerable().Reverse())
            {
                if (backups.TryGetValue(file, out string? backup) && File.Exists(backup))
                    File.Copy(backup, file, true);
                else if (File.Exists(file))
                    File.Delete(file);
            }
            throw;
        }
        finally
        {
            try { Directory.Delete(staging, true); } catch { }
        }
    }

    public void Restore()
    {
        string stateFile = Path.Combine(_stateRoot, "install-state.json");
        if (!File.Exists(stateFile)) throw new InvalidOperationException("Não há instalação gerenciada para restaurar.");
        var state = JsonSerializer.Deserialize<InstallState>(File.ReadAllText(stateFile))
            ?? throw new InvalidDataException("Manifesto de instalação inválido.");
        string csgoRoot = Path.GetFullPath(_csgoRoot) + Path.DirectorySeparatorChar;
        foreach (string file in state.InstalledFiles.AsEnumerable().Reverse())
        {
            string safeFile = Path.GetFullPath(file);
            if (!safeFile.StartsWith(csgoRoot, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Manifesto contém caminho fora da pasta do CS2.");
            if (state.Backups.TryGetValue(file, out string? backup) && File.Exists(backup))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(safeFile)!);
                File.Copy(backup, safeFile, true);
            }
            else if (File.Exists(safeFile)) File.Delete(safeFile);
        }
        File.Delete(stateFile);
    }
}