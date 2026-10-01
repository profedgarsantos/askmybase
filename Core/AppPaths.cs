using System.Diagnostics;

namespace AskMyBase.Core;

/// <summary>Caminhos de arquivos da aplicacao (tudo por usuario, em %AppData%).</summary>
public static class AppPaths
{
    /// <summary>
    /// Pasta de dados do usuario. A variavel de ambiente ASKMYBASE_HOME permite
    /// apontar para outro local (modo portatil, testes e diagnostico).
    /// </summary>
    public static string Root { get; } = ResolveRoot();

    private static string ResolveRoot()
    {
        var custom = Environment.GetEnvironmentVariable("ASKMYBASE_HOME");

        if (!string.IsNullOrWhiteSpace(custom))
            return custom!;

        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppConstants.AppName);
    }

    public static string DatabaseFile => Path.Combine(Root, "askmybase.db");
    public static string MasterFile => Path.Combine(Root, "master.json");
    public static string LogFile => Path.Combine(Root, "askmybase.log");
    public static string ExportFolder => Path.Combine(Root, "exports");

    public static void EnsureCreated()
    {
        Directory.CreateDirectory(Root);
        Directory.CreateDirectory(ExportFolder);
    }

    public static void Log(string message)
    {
        try
        {
            EnsureCreated();
            File.AppendAllText(LogFile,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}");
        }
        catch
        {
            Debug.WriteLine(message);
        }
    }
}
