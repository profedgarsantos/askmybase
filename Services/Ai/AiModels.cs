using System.Diagnostics;
using System.Net.Http;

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

    public static AiChatResponse Failure(string error, Stopwatch watch)
    {
        watch.Stop();
        return new AiChatResponse { Ok = false, Error = error, ElapsedMs = (long)watch.Elapsed.TotalMilliseconds };
    }
}
