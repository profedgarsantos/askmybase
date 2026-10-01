using System.Diagnostics;
using System.Text;
using AskMyBase.Models;

namespace AskMyBase.Services.Ai;

/// <summary>
/// Executa o Claude Code instalado na maquina em modo nao interativo (print),
/// enviando o prompt pela entrada padrao.
/// </summary>
public sealed class ClaudeCodeCliClient : IAiChatClient
{
    public string Name => "Claude Code (CLI)";

    public async Task<AiChatResponse> CompleteAsync(AiProviderConfig config, string systemPrompt, string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();
        var executable = ResolveExecutable(config);

        try
        {
            var startInfo = new ProcessStartInfo(executable)
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = AppContext.BaseDirectory
            };

            startInfo.ArgumentList.Add("-p");
            startInfo.ArgumentList.Add("--output-format");
            startInfo.ArgumentList.Add("text");

            var model = config.DefaultModel;
            if (!string.IsNullOrWhiteSpace(model))
            {
                startInfo.ArgumentList.Add("--model");
                startInfo.ArgumentList.Add(model.Trim());
            }

            using var process = new Process { StartInfo = startInfo };

            if (!process.Start())
                return AiHelpers.Failure($"Nao foi possivel iniciar '{executable}'.", watch);

            var prompt = string.Concat(systemPrompt, Environment.NewLine, Environment.NewLine, userPrompt);
            await process.StandardInput.WriteAsync(prompt);
            process.StandardInput.Close();

            var standardOutput = await process.StandardOutput.ReadToEndAsync(cancellationToken);
            var standardError = await process.StandardError.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);

            watch.Stop();

            if (process.ExitCode != 0 && string.IsNullOrWhiteSpace(standardOutput))
            {
                return new AiChatResponse
                {
                    Ok = false,
                    Error = $"claude saiu com codigo {process.ExitCode}: {AiHelpers.Truncate(standardError)}",
                    ElapsedMs = (long)watch.Elapsed.TotalMilliseconds
                };
            }

            var content = standardOutput.Trim();
            if (string.IsNullOrWhiteSpace(content))
                return AiHelpers.Failure("O Claude Code nao retornou conteudo. " + AiHelpers.Truncate(standardError), watch);

            return new AiChatResponse
            {
                Ok = true,
                Content = content,
                ElapsedMs = (long)watch.Elapsed.TotalMilliseconds
            };
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return AiHelpers.Failure(
                $"Executavel '{executable}' nao encontrado. Instale o Claude Code (npm i -g @anthropic-ai/claude-code) "
                + "ou informe o caminho completo no campo URL do provedor.", watch);
        }
        catch (Exception ex)
        {
            return AiHelpers.Failure(ex.Message, watch);
        }
    }

    /// <summary>No modo CLI o campo URL guarda o caminho do executavel (opcional).</summary>
    private static string ResolveExecutable(AiProviderConfig config)
    {
        var candidate = config.BaseUrl?.Trim();

        if (!string.IsNullOrWhiteSpace(candidate)
            && (candidate!.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
                || candidate.Contains('\\')
                || candidate.Contains('/')))
        {
            return candidate;
        }

        return "claude";
    }
}
