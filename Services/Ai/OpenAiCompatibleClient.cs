using System.Diagnostics;
using System.Text;
using System.Text.Json;
using AskMyBase.Models;

namespace AskMyBase.Services.Ai;

/// <summary>Cliente para APIs compativeis com OpenAI (ChatGPT e DeepSeek).</summary>
public sealed class OpenAiCompatibleClient : IAiChatClient
{
    public string Name => "OpenAI compativel";

    public async Task<AiChatResponse> CompleteAsync(AiProviderConfig config, string systemPrompt, string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();

        if (string.IsNullOrWhiteSpace(config.ApiKey))
            return AiHelpers.Failure($"{config.Display}: informe a API key na tela de Inteligencia Artificial.", watch);

        var model = config.EffectiveModel;
        var isReasoning = AiHelpers.IsReasoningModel(model);

        var payload = new Dictionary<string, object?>
        {
            ["model"] = model,
            ["messages"] = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            }
        };

        if (isReasoning)
        {
            payload["max_completion_tokens"] = config.MaxTokens;
        }
        else
        {
            payload["max_tokens"] = config.MaxTokens;

            // Alguns modelos recusam "temperature" (HTTP 400); nesse caso o parametro
            // e omitido e vale o padrao do provedor.
            if (AiHelpers.SupportsTemperature(config))
                payload["temperature"] = config.Temperature;
        }

        try
        {
            var (response, body) = await SendAsync(config, payload, cancellationToken);

            if (!response.IsSuccessStatusCode && payload.ContainsKey("temperature")
                && response.StatusCode == System.Net.HttpStatusCode.BadRequest
                && AiHelpers.IndicatesTemperatureUnsupported(body))
            {
                // Aprende a capacidade e repete a chamada sem o parametro, para que
                // catalogos desatualizados nao quebrem a analise.
                response.Dispose();
                AiHelpers.MarkTemperatureUnsupported(config);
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

                using var document = JsonDocument.Parse(body);
                var root = document.RootElement;

                var content = string.Empty;
                if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var message = choices[0].GetProperty("message");

                    if (message.TryGetProperty("content", out var text) && text.ValueKind == JsonValueKind.String)
                        content = text.GetString() ?? string.Empty;

                    // DeepSeek Reasoner devolve o raciocinio em reasoning_content.
                    if (string.IsNullOrWhiteSpace(content)
                        && message.TryGetProperty("reasoning_content", out var reasoning)
                        && reasoning.ValueKind == JsonValueKind.String)
                    {
                        content = reasoning.GetString() ?? string.Empty;
                    }
                }

                if (string.IsNullOrWhiteSpace(content))
                    return AiHelpers.Failure("A resposta nao trouxe conteudo. Corpo: " + AiHelpers.Truncate(body, 400), watch);

                int? promptTokens = null;
                int? completionTokens = null;
                if (root.TryGetProperty("usage", out var usage))
                {
                    if (usage.TryGetProperty("prompt_tokens", out var pt) && pt.TryGetInt32(out var promptValue))
                        promptTokens = promptValue;
                    if (usage.TryGetProperty("completion_tokens", out var ct) && ct.TryGetInt32(out var completionValue))
                        completionTokens = completionValue;
                }

                watch.Stop();
                return new AiChatResponse
                {
                    Ok = true,
                    Content = content,
                    ElapsedMs = (long)watch.Elapsed.TotalMilliseconds,
                    PromptTokens = promptTokens,
                    CompletionTokens = completionTokens
                };
            }
        }
        catch (Exception ex)
        {
            return AiHelpers.Failure(ex.Message, watch);
        }
    }

    private static async Task<(HttpResponseMessage Response, string Body)> SendAsync(
        AiProviderConfig config, Dictionary<string, object?> payload, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post,
            AiHelpers.Endpoint(config.EffectiveBaseUrl, "/chat/completions"));

        request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + config.ApiKey.Trim());
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        var response = await AiHttp.Client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return (response, body);
    }
}
