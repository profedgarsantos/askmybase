using System.Diagnostics;
using System.Text;
using System.Text.Json;
using AskMyBase.Models;

namespace AskMyBase.Services.Ai;

/// <summary>Cliente da API de mensagens da Anthropic (Claude).</summary>
public sealed class AnthropicClient : IAiChatClient
{
    /// <summary>Teto do limite de saida usado na repeticao automatica.</summary>
    private const int MaxRetryTokens = 32_000;

    /// <summary>Partes relevantes de uma resposta bem-sucedida da API de mensagens.</summary>
    private sealed record ParsedResponse(string Content, string StopReason, string BlockTypes,
        int? InputTokens, int? OutputTokens);

    public string Name => "Anthropic";

    public async Task<AiChatResponse> CompleteAsync(AiProviderConfig config, string systemPrompt, string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();

        if (string.IsNullOrWhiteSpace(config.ApiKey))
            return AiHelpers.Failure($"{config.Display}: informe a API key na tela de Inteligencia Artificial.", watch);

        var supportsTemperature = AiHelpers.SupportsTemperature(config);

        var payload = new Dictionary<string, object?>
        {
            ["model"] = config.EffectiveModel,
            ["max_tokens"] = config.MaxTokens,
            ["system"] = systemPrompt,
            ["messages"] = new object[]
            {
                new { role = "user", content = userPrompt }
            }
        };

        // Modelos recentes recusam "temperature" (HTTP 400); nesse caso o parametro
        // e omitido e vale o padrao do provedor.
        if (supportsTemperature)
            payload["temperature"] = config.Temperature;

        try
        {
            // Modelos com raciocinio podem consumir todo o limite de saida "pensando"
            // e devolver a resposta sem texto (stop_reason: max_tokens). Nesse caso a
            // chamada e repetida uma vez com mais espaco para a resposta final.
            for (var attempt = 0; ; attempt++)
            {
                var (response, body) = await SendAsync(config, payload, cancellationToken);

                if (!response.IsSuccessStatusCode && supportsTemperature
                    && response.StatusCode == System.Net.HttpStatusCode.BadRequest
                    && AiHelpers.IndicatesTemperatureUnsupported(body))
                {
                    // Aprende a capacidade e repete a chamada sem o parametro, para que
                    // catalogos desatualizados nao quebrem a analise.
                    response.Dispose();
                    AiHelpers.MarkTemperatureUnsupported(config);
                    supportsTemperature = false;
                    payload.Remove("temperature");

                    (response, body) = await SendAsync(config, payload, cancellationToken);
                }

                using (response)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        var reason = AiHelpers.ApiErrorMessage(body);
                        var hint = response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                            ? AiHelpers.UnauthorizedHint(config.ApiKey)
                            : string.Empty;

                        return AiHelpers.Failure(
                            $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}"
                            + (string.IsNullOrWhiteSpace(reason) ? string.Empty : ": " + reason)
                            + "." + hint + " Resposta: " + AiHelpers.Truncate(body), watch);
                    }

                    var parsed = Parse(body);

                    if (!string.IsNullOrWhiteSpace(parsed.Content))
                    {
                        watch.Stop();
                        return new AiChatResponse
                        {
                            Ok = true,
                            Content = parsed.Content,
                            ElapsedMs = (long)watch.Elapsed.TotalMilliseconds,
                            PromptTokens = parsed.InputTokens,
                            CompletionTokens = parsed.OutputTokens
                        };
                    }

                    if (attempt == 0 && parsed.StopReason == "max_tokens")
                    {
                        // Folga maior que o dobro: o raciocinio pode consumir varios milhares
                        // de tokens antes de comecar o texto final.
                        var larger = Math.Min(Math.Max(config.MaxTokens * 4, 16_384), MaxRetryTokens);
                        if (larger > config.MaxTokens)
                        {
                            payload["max_tokens"] = larger;
                            continue;
                        }
                    }

                    return AiHelpers.Failure(EmptyContentMessage(parsed, body), watch);
                }
            }
        }
        catch (Exception ex)
        {
            return AiHelpers.Failure(ex.Message, watch);
        }
    }

    /// <summary>Extrai o texto, o motivo de parada e o consumo de tokens da resposta.</summary>
    private static ParsedResponse Parse(string body)
    {
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;

        var builder = new StringBuilder();
        var types = new List<string>();
        if (root.TryGetProperty("content", out var blocks) && blocks.ValueKind == JsonValueKind.Array)
        {
            foreach (var block in blocks.EnumerateArray())
            {
                var blockType = block.TryGetProperty("type", out var type) ? type.GetString() : null;

                if (!string.IsNullOrWhiteSpace(blockType) && !types.Contains(blockType))
                    types.Add(blockType);

                if (blockType == "text"
                    && block.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
                {
                    builder.AppendLine(text.GetString());
                }
            }
        }

        var stopReason = root.TryGetProperty("stop_reason", out var stop) && stop.ValueKind == JsonValueKind.String
            ? stop.GetString() ?? string.Empty
            : string.Empty;

        int? inputTokens = null;
        int? outputTokens = null;
        if (root.TryGetProperty("usage", out var usage))
        {
            if (usage.TryGetProperty("input_tokens", out var input) && input.TryGetInt32(out var inputValue))
                inputTokens = inputValue;
            if (usage.TryGetProperty("output_tokens", out var output) && output.TryGetInt32(out var outputValue))
                outputTokens = outputValue;
        }

        return new ParsedResponse(builder.ToString().Trim(), stopReason, string.Join(", ", types),
            inputTokens, outputTokens);
    }

    /// <summary>Explica por que uma resposta HTTP 200 veio sem texto.</summary>
    private static string EmptyContentMessage(ParsedResponse parsed, string body)
    {
        if (parsed.StopReason == "max_tokens")
            return "A resposta parou no limite de tokens sem trazer o texto (stop_reason: max_tokens). "
                   + "Aumente o maximo de tokens do provedor na tela de Inteligencia Artificial e tente novamente.";

        if (parsed.StopReason == "refusal")
            return "O provedor recusou responder a este conteudo (stop_reason: refusal). "
                   + "Reduza ou ajuste o conteudo enviado e tente novamente.";

        var stop = string.IsNullOrWhiteSpace(parsed.StopReason) ? "nao informado" : parsed.StopReason;
        var types = string.IsNullOrWhiteSpace(parsed.BlockTypes) ? "nenhum" : parsed.BlockTypes;

        return $"A resposta nao trouxe texto (stop_reason: {stop}; blocos recebidos: {types}). Corpo: "
               + AiHelpers.Truncate(body, 400);
    }

    private static async Task<(HttpResponseMessage Response, string Body)> SendAsync(
        AiProviderConfig config, Dictionary<string, object?> payload, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post,
            AiHelpers.Endpoint(config.EffectiveBaseUrl, "/messages"));

        request.Headers.TryAddWithoutValidation("x-api-key", config.ApiKey.Trim());
        request.Headers.TryAddWithoutValidation("anthropic-version", "2023-06-01");
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        var response = await AiHttp.Client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return (response, body);
    }
}
