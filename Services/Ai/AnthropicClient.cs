using System.Diagnostics;
using System.Text;
using System.Text.Json;
using AskMyBase.Models;

namespace AskMyBase.Services.Ai;

/// <summary>Cliente da API de mensagens da Anthropic (Claude).</summary>
public sealed class AnthropicClient : IAiChatClient
{
    public string Name => "Anthropic";

    public async Task<AiChatResponse> CompleteAsync(AiProviderConfig config, string systemPrompt, string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();

        if (string.IsNullOrWhiteSpace(config.ApiKey))
            return AiHelpers.Failure($"{config.Display}: informe a API key na tela de Inteligencia Artificial.", watch);

        var payload = new Dictionary<string, object?>
        {
            ["model"] = config.EffectiveModel,
            ["max_tokens"] = config.MaxTokens,
            ["system"] = systemPrompt,
            ["temperature"] = config.Temperature,
            ["messages"] = new object[]
            {
                new { role = "user", content = userPrompt }
            }
        };

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post,
                AiHelpers.Endpoint(config.EffectiveBaseUrl, "/messages"));

            request.Headers.TryAddWithoutValidation("x-api-key", config.ApiKey.Trim());
            request.Headers.TryAddWithoutValidation("anthropic-version", "2023-06-01");
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            using var response = await AiHttp.Client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                return AiHelpers.Failure($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}: {AiHelpers.Truncate(body)}", watch);

            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;

            var builder = new StringBuilder();
            if (root.TryGetProperty("content", out var blocks))
            {
                foreach (var block in blocks.EnumerateArray())
                {
                    if (block.TryGetProperty("type", out var type) && type.GetString() == "text"
                        && block.TryGetProperty("text", out var text))
                    {
                        builder.AppendLine(text.GetString());
                    }
                }
            }

            var content = builder.ToString().Trim();
            if (string.IsNullOrWhiteSpace(content))
                return AiHelpers.Failure("A resposta nao trouxe conteudo. Corpo: " + AiHelpers.Truncate(body, 400), watch);

            int? inputTokens = null;
            int? outputTokens = null;
            if (root.TryGetProperty("usage", out var usage))
            {
                if (usage.TryGetProperty("input_tokens", out var input) && input.TryGetInt32(out var inputValue))
                    inputTokens = inputValue;
                if (usage.TryGetProperty("output_tokens", out var output) && output.TryGetInt32(out var outputValue))
                    outputTokens = outputValue;
            }

            watch.Stop();
            return new AiChatResponse
            {
                Ok = true,
                Content = content,
                ElapsedMs = (long)watch.Elapsed.TotalMilliseconds,
                PromptTokens = inputTokens,
                CompletionTokens = outputTokens
            };
        }
        catch (Exception ex)
        {
            return AiHelpers.Failure(ex.Message, watch);
        }
    }
}
