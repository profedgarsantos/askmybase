using System.Text;

namespace AskMyBase.Services;

public sealed class SourceScanOptions
{
    public List<string> Extensions { get; set; } = new()
    {
        ".cs", ".vb", ".ts", ".tsx", ".js", ".jsx", ".py", ".java", ".kt", ".go", ".rb", ".php",
        ".sql", ".prisma", ".json", ".xml", ".yml", ".yaml", ".cshtml", ".razor", ".vue", ".config", ".props", ".targets"
    };

    public int MaxFiles { get; set; } = 400;
    public int MaxFileChars { get; set; } = 40_000;
    public int MaxTotalChars { get; set; } = 400_000;

    public string[] ExcludedFolders { get; set; } =
    {
        "bin", "obj", ".git", ".vs", ".vscode", "node_modules", "dist", "build", "out", "packages",
        "coverage", "vendor", ".next", ".idea", "wwwroot", "lib", "packages-cache", "logs"
    };
}

public sealed class ScannedFile
{
    public string RelativePath { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public int Characters => Content.Length;
}

public sealed class SourceScanResult
{
    public string RootFolder { get; init; } = string.Empty;
    public List<ScannedFile> Files { get; init; } = new();
    public int SkippedFiles { get; init; }
    public int TotalCharacters { get; init; }
    public string Digest { get; init; } = string.Empty;
    public DateTime ScannedUtc { get; init; } = DateTime.UtcNow;

    public string Summary =>
        $"{Files.Count} arquivo(s), {TotalCharacters:N0} caracteres lidos, {SkippedFiles} arquivo(s) ignorado(s)";
}

/// <summary>Le a pasta de um projeto do usuario e monta um resumo textual usado pela IA.</summary>
public static class SourceCodeScanner
{
    public static SourceScanResult Scan(string folder, SourceScanOptions options, CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(folder))
            throw new DirectoryNotFoundException("Pasta nao encontrada: " + folder);

        var excluded = new HashSet<string>(options.ExcludedFolders, StringComparer.OrdinalIgnoreCase);
        var extensions = new HashSet<string>(options.Extensions, StringComparer.OrdinalIgnoreCase);

        var candidates = new List<string>();
        Collect(folder, candidates, excluded, options, cancellationToken);

        // Arquivos que costumam descrever regras vem primeiro.
        var priority = new[] { "model", "entity", "schema", "dto", "valid", "rule", "repository", "context", "migration", "enum" };

        candidates.Sort((left, right) =>
        {
            var leftScore = priority.Any(p => Path.GetFileName(left).Contains(p, StringComparison.OrdinalIgnoreCase)) ? 0 : 1;
            var rightScore = priority.Any(p => Path.GetFileName(right).Contains(p, StringComparison.OrdinalIgnoreCase)) ? 0 : 1;
            return leftScore != rightScore ? leftScore.CompareTo(rightScore) : string.Compare(left, right, StringComparison.OrdinalIgnoreCase);
        });

        var files = new List<ScannedFile>();
        var digest = new StringBuilder();
        var skipped = 0;
        var totalChars = 0;

        foreach (var path in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (files.Count >= options.MaxFiles || totalChars >= options.MaxTotalChars)
            {
                skipped++;
                continue;
            }

            try
            {
                if (!extensions.Contains(Path.GetExtension(path)))
                {
                    skipped++;
                    continue;
                }

                var info = new FileInfo(path);
                if (info.Length > 2_000_000)
                {
                    skipped++;
                    continue;
                }

                var content = File.ReadAllText(path);
                if (content.Contains('\0'))
                {
                    skipped++;
                    continue;
                }

                if (content.Length > options.MaxFileChars)
                    content = content[..options.MaxFileChars] + Environment.NewLine + "// ... (arquivo truncado) ...";

                var relative = Path.GetRelativePath(folder, path);
                files.Add(new ScannedFile { RelativePath = relative, Content = content });
                totalChars += content.Length;

                digest.AppendLine("### ARQUIVO: " + relative);
                digest.AppendLine(content);
                digest.AppendLine();
            }
            catch
            {
                skipped++;
            }
        }

        return new SourceScanResult
        {
            RootFolder = folder,
            Files = files,
            SkippedFiles = skipped,
            TotalCharacters = totalChars,
            Digest = digest.ToString()
        };
    }

    private static void Collect(string folder, List<string> files, HashSet<string> excludedFolders,
        SourceScanOptions options, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IEnumerable<string> children;
        try
        {
            children = Directory.EnumerateFileSystemEntries(folder, "*", SearchOption.TopDirectoryOnly);
        }
        catch
        {
            return;
        }

        foreach (var child in children)
        {
            var name = Path.GetFileName(child);

            if (Directory.Exists(child))
            {
                if (excludedFolders.Contains(name) || name.StartsWith('.'))
                    continue;

                Collect(child, files, excludedFolders, options, cancellationToken);
            }
            else
            {
                files.Add(child);
            }
        }
    }
}
