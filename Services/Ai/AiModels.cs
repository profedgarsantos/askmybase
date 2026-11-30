using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;

namespace AskMyBase.Services.Ai;

public sealed class AiChatResponse
{
    public bool Ok { get; init; }
    public string Content { get; init; } = string.Empty;
    public string Error { get; init; } = string.Empty;
    public long ElapsedMs { get; init; }
    public int? PromptTokens { get; init; }
    public int? CompletionTokens { get; init; }

    public string Detail => Ok
        ? $"{ElapsedMs / 1000.0:N1}s" + (CompletionTokens is null ? string.Empty : $" - {CompletionTokens:N0} tokens de saida")
        : Error;
}

public interface IAiChatClient
{
    string Name { get; }

    Task<AiChatResponse> CompleteAsync(AskMyBase.Models.AiProviderConfig config, string systemPrompt,
        string userPrompt, CancellationToken cancellationToken = default);
}

internal static class AiHttp
{
    /// <summary>Cliente unico e reutilizado; analises longas exigem timeout generoso.</summary>
    public static HttpClient Client { get; } = new() { Timeout = TimeSpan.FromMinutes(15) };
}

internal static class AiHelpers
{
    public static string Truncate(string value, int max = 800)
        => string.IsNullOrEmpty(value) ? string.Empty : value.Length <= max ? value : value[..max] + "...";

    public static string Endpoint(string baseUrl, string path)
    {
        var clean = (baseUrl ?? string.Empty).TrimEnd('/');
        if (clean.EndsWith("/v1", StringComparison.OrdinalIgnoreCase))
            return clean + path;

        return clean + "/v1" + path;
    }

    public static bool IsReasoningModel(string model)
    {
        var lower = model.ToLowerInvariant();
        return lower.StartsWith("o1") || lower.StartsWith("o3") || lower.StartsWith("o4")
               || lower.StartsWith("gpt-5");
    }

    /// <summary>
    /// Mensagem devolvida pelo provedor no JSON de erro (campo "error.message"),
    /// ou vazio quando o corpo nao segue esse formato.
    /// </summary>
    public static string ApiErrorMessage(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);

            if (!document.RootElement.TryGetProperty("error", out var error))
                return string.Empty;

            if (error.ValueKind == JsonValueKind.Object
                && error.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String)
                return message.GetString() ?? string.Empty;

            return error.ValueKind == JsonValueKind.String ? error.GetString() ?? string.Empty : string.Empty;
        }
        catch (JsonException)
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Explicacao adicional para HTTP 401: a API recusou a chave, quase sempre por
    /// copia incompleta (a chave e longa) ou por ter sido revogada no painel.
    /// </summary>
    public static string UnauthorizedHint(string apiKey)
        => $" A chave enviada tem {apiKey.Trim().Length} caracteres; copie a API key inteira no painel "
           + "do provedor e confira se ela nao foi revogada.";

    /// <summary>O modelo aceita o parametro "temperature"? Consulta o catalogo local.</summary>
    public static bool SupportsTemperature(AskMyBase.Models.AiProviderConfig config)
    {
        try
        {
            return !AppServices.IsUnlocked || AppServices.Current.Catalog.SupportsTemperature(config);
        }
        catch
        {
            return true;
        }
    }

    /// <summary>Guarda no catalogo que o provedor recusou "temperature" para o modelo.</summary>
    public static void MarkTemperatureUnsupported(AskMyBase.Models.AiProviderConfig config)
    {
        try
        {
            if (AppServices.IsUnlocked)
                AppServices.Current.Catalog.MarkTemperatureUnsupported(config);
        }
        catch
        {
            // O aprendizado e apenas uma otimizacao; a chamada segue sem o parametro.
        }
    }

    /// <summary>O corpo do HTTP 400 indica que o modelo nao aceita "temperature"?</summary>
    public static bool IndicatesTemperatureUnsupported(string body)
    {
        if (string.IsNullOrWhiteSpace(body)
            || !body.Contains("temperature", StringComparison.OrdinalIgnoreCase))
            return false;

        return body.Contains("deprecated", StringComparison.OrdinalIgnoreCase)
               || body.Contains("unsupported", StringComparison.OrdinalIgnoreCase)
               || body.Contains("not supported", StringComparison.OrdinalIgnoreCase);
    }

    public static AiChatResponse Failure(string error, Stopwatch watch)
    {
        watch.Stop();
        return new AiChatResponse { Ok = false, Error = error, ElapsedMs = (long)watch.Elapsed.TotalMilliseconds };
    }
}
