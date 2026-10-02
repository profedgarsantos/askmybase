using AskMyBase.Core;
using AskMyBase.Data;

namespace AskMyBase.Services;

/// <summary>Dados da empresa (nome ou nome do responsavel e logo) usados no cabecalho do PDF.</summary>
public sealed class CompanyInfo
{
    public string Name { get; init; } = string.Empty;
    public string? LogoPath { get; init; }

    /// <summary>Ha um logo valido gravado na pasta de dados?</summary>
    public bool HasLogo => !string.IsNullOrWhiteSpace(LogoPath) && File.Exists(LogoPath);
}

/// <summary>
/// Guarda no cofre local o nome e o logo da empresa. O logo e copiado para a
/// pasta de dados, para que o PDF continue funcionando mesmo se o arquivo
/// original for movido ou apagado.
/// </summary>
public sealed class CompanyService
{
    private const string NameKey = "Company.Name";
    private const string LogoKey = "Company.LogoPath";

    private readonly AppDatabase _database;

    public CompanyService(AppDatabase database) => _database = database;

    public CompanyInfo Load() => new()
    {
        Name = _database.GetSetting(NameKey) ?? string.Empty,
        LogoPath = _database.GetSetting(LogoKey)
    };

    public void SaveName(string name) => _database.SetSetting(NameKey, (name ?? string.Empty).Trim());

    /// <summary>Copia a imagem escolhida para a pasta de dados e devolve o novo caminho.</summary>
    public string SaveLogo(string sourcePath)
    {
        AppPaths.EnsureCreated();

        var extension = Path.GetExtension(sourcePath);

        if (string.IsNullOrWhiteSpace(extension))
            extension = ".png";

        var destination = Path.Combine(AppPaths.Root, "empresa-logo" + extension.ToLowerInvariant());

        DeleteStoredLogos();
        File.Copy(sourcePath, destination, overwrite: true);
        _database.SetSetting(LogoKey, destination);

        return destination;
    }

    public void ClearLogo()
    {
        DeleteStoredLogos();
        _database.SetSetting(LogoKey, string.Empty);
    }

    private static void DeleteStoredLogos()
    {
        if (!Directory.Exists(AppPaths.Root))
            return;

        foreach (var file in Directory.EnumerateFiles(AppPaths.Root, "empresa-logo.*"))
        {
            try
            {
                File.Delete(file);
            }
            catch (IOException)
            {
                // Arquivo em uso por outro processo: o novo logo substitui o registro mesmo assim.
            }
        }
    }
}
