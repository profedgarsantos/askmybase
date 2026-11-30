using System.Diagnostics;
using System.Text.Json;
using AskMyBase.Data;
using AskMyBase.Models;
using AskMyBase.Services.Ai;

namespace AskMyBase.Services;

/// <summary>
/// Catalogo hibrido: uma lista embutida (offline) e uma lista atualizada sob demanda
/// a partir das APIs da OpenAI, Anthropic e DeepSeek, os provedores usados pelo app.
/// </summary>
public sealed class ModelCatalogService
{
    private const int NewThresholdDays = 90;

    /// <summary>
    /// Catalogo publico de modelos (sem autenticacao), mantido pela comunidade models.dev.
    /// Traz os identificadores nativos de cada provedor e a data de lancamento, o que
    /// permite listar os modelos recentes sem exigir API key.
    /// </summary>
    private const string PublicCatalogUrl = "https://models.dev/api.json";

    /// <summary>Nome do provedor no catalogo publico.</summary>
    private static readonly Dictionary<AiProviderKind, string> PublicCatalogIds = new()
    {
        [AiProviderKind.ChatGpt] = "openai",
        [AiProviderKind.ClaudeCode] = "anthropic",
        [AiProviderKind.DeepSeek] = "deepseek"
    };

    /// <summary>Provedores realmente usados pela aplicacao; os demais saem do catalogo.</summary>
    private static readonly string[] SupportedProviders = { "OpenAI", "Anthropic", "DeepSeek" };

    private readonly ModelCatalogRepository _repository;
    private readonly AiProviderRepository _providers;

    public ModelCatalogService(ModelCatalogRepository repository, AiProviderRepository providers)
    {
        _repository = repository;
        _providers = providers;
    }

    public List<ModelCatalogEntry> GetAll() => _repository.GetAll();

    public List<ModelCatalogEntry> ForProvider(string provider)
        => _repository.GetAll().Where(e => e.Provider.Equals(provider, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<ModelCatalogEntry> ForProvider(AiProviderKind kind)
        => ForProvider(AiProviderInfo.CatalogProvider(kind));

    /// <summary>Modelos de um provedor cadastrado (inclusive os personalizados).</summary>
    public List<ModelCatalogEntry> ForProvider(AiProviderConfig provider)
        => ForProvider(AiProviderInfo.CatalogProvider(provider));

    /// <summary>
    /// O modelo aceita o parametro "temperature"? Consulta o catalogo local; quando a
    /// capacidade e desconhecida assume que aceita (modelos antigos em geral aceitam).
    /// </summary>
    public bool SupportsTemperature(AiProviderConfig provider, string? modelId = null)
    {
        var model = string.IsNullOrWhiteSpace(modelId) ? provider.EffectiveModel : modelId.Trim();

        if (string.IsNullOrWhiteSpace(model))
            return true;

        var entry = ForProvider(provider)
            .FirstOrDefault(e => e.ModelId.Equals(model, StringComparison.OrdinalIgnoreCase));

        return entry?.SupportsTemperature != false;
    }

    /// <summary>
    /// Registra que o provedor recusou "temperature" para o modelo (HTTP 400), para
    /// que as proximas chamadas omitam o parametro sem nova tentativa.
    /// </summary>
    public void MarkTemperatureUnsupported(AiProviderConfig provider)
        => _repository.SetTemperatureSupport(AiProviderInfo.CatalogProvider(provider),
            provider.EffectiveModel, false);

    /// <summary>Insere a lista embutida na primeira execucao (nao sobrescreve dados ja sincronizados).</summary>
    public void EnsureSeeded()
    {
        _repository.Upsert(StaticModelCatalog.All);

        // Mantem os modelos dos tres provedores embutidos e tambem os de cada
        // provedor personalizado, identificado pelo nome dado pelo usuario.
        var keep = SupportedProviders
            .Concat(_providers.GetAll()
                .Where(p => p.Kind == AiProviderKind.Custom && !string.IsNullOrWhiteSpace(p.DisplayName))
                .Select(p => p.DisplayName.Trim()))
            .ToList();

        _repository.DeleteProvidersExcept(keep);
        _repository.DeleteNonNativeIds(SupportedProviders);
        _repository.RefreshNewFlags(NewThresholdDays);
    }

    /// <summary>
    /// Atualiza o catalogo com os modelos mais recentes do provedor e devolve os
    /// identificadores, do mais novo para o mais antigo. Usado pelo botao "Atualizar
    /// modelos" da tela de Inteligencia Artificial. Os provedores embutidos sao lidos
    /// do catalogo publico models.dev, por isso nao dependem de API key; apenas os
    /// provedores personalizados consultam a propria API.
    /// </summary>
    public async Task<List<string>> RefreshRecentAsync(AiProviderConfig provider, int take,
        CancellationToken cancellationToken = default)
    {
        var entries = await ReadModelsAsync(provider, cancellationToken);

        UpsertLive(AiProviderInfo.CatalogProvider(provider), entries);

        _repository.DeleteNonNativeIds(SupportedProviders);
        _repository.RefreshNewFlags(NewThresholdDays);

        return entries
            .OrderByDescending(e => e.ReleasedUtc ?? DateTime.MinValue)
            .ThenBy(e => e.ModelId, StringComparer.OrdinalIgnoreCase)
            .Select(e => e.ModelId)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(take <= 0 ? entries.Count : take)
            .ToList();
    }

    /// <summary>
    /// Identificador nativo da API: sem prefixo de agregador ("provedor/modelo") e sem
    /// sufixo de variante (":batch", ":free"). Formatos assim nao existem nas APIs
    /// diretas e nao podem ser usados nas chamadas de analise.
    /// </summary>
    private static bool IsNativeId(string id)
        => !id.Contains('/') && !id.Contains(':');

    /// <summary>
    /// Grava os modelos vindos da API. Quando o provedor nao informa a data de lancamento,
    /// um modelo visto pela primeira vez e datado de agora para entrar como "recente".
    /// </summary>
    private void UpsertLive(string providerName, List<ModelCatalogEntry> entries)
    {
        var known = _repository.GetAll()
            .Where(e => e.Provider.Equals(providerName, StringComparison.OrdinalIgnoreCase))
            .Select(e => e.ModelId)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in entries.Where(e => e.ReleasedUtc is null && !known.Contains(e.ModelId)))
            entry.ReleasedUtc = DateTime.UtcNow;

        _repository.Upsert(entries);
    }

    /// <summary>
    /// Escolhe a origem da lista: os provedores embutidos vem do catalogo publico
    /// (sem API key); os personalizados, da propria API. Se o catalogo publico falhar
    /// e houver chave cadastrada, a API do provedor e usada como alternativa.
    /// </summary>
    private async Task<List<ModelCatalogEntry>> ReadModelsAsync(AiProviderConfig provider,
        CancellationToken ct)
    {
        if (provider.Kind != AiProviderKind.Custom)
        {
            try
            {
                return await ReadPublicModelsAsync(provider, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                if (string.IsNullOrWhiteSpace(provider.ApiKey))
                    throw new InvalidOperationException(
                        "nao foi possivel ler o catalogo publico de modelos (" + ex.Message
                        + ") e nao ha API key cadastrada para consultar o provedor");

                // Com chave cadastrada, tenta a API oficial do provedor.
            }
        }

        return await ReadLiveModelsAsync(provider, ct);
    }

    /// <summary>
    /// Le os modelos do catalogo publico models.dev, que nao exige autenticacao.
    /// Devolve os identificadores nativos, com nome, data de lancamento e contexto.
    /// </summary>
    private async Task<List<ModelCatalogEntry>> ReadPublicModelsAsync(AiProviderConfig provider,
        CancellationToken ct)
    {
        if (!PublicCatalogIds.TryGetValue(provider.Kind, out var publicId))
            throw new InvalidOperationException("provedor sem catalogo publico");

        using var response = await AiHttp.Client.GetAsync(PublicCatalogUrl, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"HTTP {(int)response.StatusCode} no catalogo publico de modelos");

        using var document = JsonDocument.Parse(body);

        if (!document.RootElement.TryGetProperty(publicId, out var providerNode)
            || !providerNode.TryGetProperty("models", out var models))
            throw new InvalidOperationException("o catalogo publico nao trouxe os modelos do provedor");

        var providerName = AiProviderInfo.CatalogProvider(provider);
        var requiresChatFilter = provider.Kind == AiProviderKind.ChatGpt;
        var entries = new List<ModelCatalogEntry>();

        foreach (var item in models.EnumerateObject())
        {
            var id = item.Name;

            if (!IsNativeId(id) || (requiresChatFilter && !LooksLikeChatModel(id)))
                continue;

            var model = item.Value;
            var display = model.TryGetProperty("name", out var nameValue) ? nameValue.GetString() : null;

            int? contextLength = null;
            if (model.TryGetProperty("limit", out var limit)
                && limit.TryGetProperty("context", out var contextValue)
                && contextValue.TryGetInt32(out var context))
            {
                contextLength = context;
            }

            // O catalogo publico informa se o modelo aceita "temperature"; modelos
            // recentes trazem false (o parametro foi descontinuado).
            bool? supportsTemperature = null;
            if (model.TryGetProperty("temperature", out var temperatureValue)
                && (temperatureValue.ValueKind == JsonValueKind.True || temperatureValue.ValueKind == JsonValueKind.False))
            {
                supportsTemperature = temperatureValue.GetBoolean();
            }

            entries.Add(new ModelCatalogEntry
            {
                Provider = providerName,
                ModelId = id,
                DisplayName = string.IsNullOrWhiteSpace(display) ? id : display!,
                ContextLength = contextLength,
                ReleasedUtc = ReadDate(model, "release_date"),
                SupportsTemperature = supportsTemperature,
                Source = ModelSource.Live,
                FetchedUtc = DateTime.UtcNow,
                Notes = "Sincronizado do catalogo publico models.dev."
            });
        }

        if (entries.Count == 0)
            throw new InvalidOperationException("o catalogo publico nao devolveu nenhum modelo utilizavel");

        return entries;
    }

    /// <summary>
    /// Le a lista de modelos da API do provedor e destaca apenas os que podem ser
    /// chamados: identificadores nativos, com os filtros proprios de cada servico.
    /// </summary>
    private async Task<List<ModelCatalogEntry>> ReadLiveModelsAsync(AiProviderConfig provider,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(provider.ApiKey))
            throw new InvalidOperationException("sem API key cadastrada");

        var isClaude = provider.Kind == AiProviderKind.ClaudeCode;

        if (isClaude && provider.Mode != AiInvocationMode.Api)
            throw new InvalidOperationException("no modo CLI o provedor nao expoe a lista de modelos");

        var path = isClaude ? "/models?limit=100" : "/models";

        using var request = new HttpRequestMessage(HttpMethod.Get,
            AiHelpers.Endpoint(provider.EffectiveBaseUrl, path));

        if (isClaude)
        {
            request.Headers.TryAddWithoutValidation("x-api-key", provider.ApiKey.Trim());
            request.Headers.TryAddWithoutValidation("anthropic-version", "2023-06-01");
        }
        else
        {
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + provider.ApiKey.Trim());
        }

        using var response = await AiHttp.Client.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"HTTP {(int)response.StatusCode} ao listar os modelos");

        using var document = JsonDocument.Parse(body);

        if (!document.RootElement.TryGetProperty("data", out var data))
            throw new InvalidOperationException("a resposta nao trouxe a lista de modelos");

        var providerName = AiProviderInfo.CatalogProvider(provider);
        var takesOpenAiDates = provider.Kind == AiProviderKind.ChatGpt;

        // Ids de agregador/variante nao existem nas APIs diretas dos provedores
        // embutidos; nos personalizados sao aceitos (muitos usam barra no id).
        var requiresNativeId = provider.Kind != AiProviderKind.Custom;
        var entries = new List<ModelCatalogEntry>();

        foreach (var item in data.EnumerateArray())
        {
            var id = item.TryGetProperty("id", out var idValue) ? idValue.GetString() : null;

            if (string.IsNullOrWhiteSpace(id) || (requiresNativeId && !IsNativeId(id!)))
                continue;

            if (takesOpenAiDates && !LooksLikeChatModel(id!))
                continue;

            var display = item.TryGetProperty("display_name", out var displayValue)
                ? displayValue.GetString()
                : null;

            entries.Add(new ModelCatalogEntry
            {
                Provider = providerName,
                ModelId = id!,
                DisplayName = string.IsNullOrWhiteSpace(display) ? id! : display!,
                ReleasedUtc = takesOpenAiDates ? ReadUnixSeconds(item, "created") : ReadDate(item, "created_at"),
                Source = ModelSource.Live,
                FetchedUtc = DateTime.UtcNow,
                Notes = "Sincronizado da API de " + providerName + "."
            });
        }

        if (entries.Count == 0)
            throw new InvalidOperationException("a API nao devolveu nenhum modelo utilizavel");

        return entries;
    }

    private static bool LooksLikeChatModel(string id)
    {
        var lower = id.ToLowerInvariant();

        string[] blocked = { "audio", "realtime", "transcribe", "tts", "whisper", "image", "dall-e",
            "embedding", "moderation", "search", "davinci", "babbage", "sora", "computer-use" };

        if (blocked.Any(lower.Contains))
            return false;

        return lower.StartsWith("gpt") || lower.StartsWith("o1") || lower.StartsWith("o3")
               || lower.StartsWith("o4") || lower.StartsWith("chatgpt");
    }

    private static DateTime? ReadUnixSeconds(JsonElement item, string property)
    {
        if (!item.TryGetProperty(property, out var value))
            return null;

        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var seconds) && seconds > 0)
        {
            try
            {
                return DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;
            }
            catch
            {
                return null;
            }
        }

        return null;
    }

    private static DateTime? ReadDate(JsonElement item, string property)
    {
        if (!item.TryGetProperty(property, out var value) || value.ValueKind != JsonValueKind.String)
            return null;

        return DateTime.TryParse(value.GetString(), null, System.Globalization.DateTimeStyles.RoundtripKind, out var parsed)
            ? parsed.ToUniversalTime()
            : null;
    }
}

/// <summary>Lista embutida, usada offline e como base antes da primeira sincronizacao.</summary>
public static class StaticModelCatalog
{
    private static ModelCatalogEntry Entry(string provider, string modelId, string displayName, string note)
        => new()
        {
            Provider = provider,
            ModelId = modelId,
            DisplayName = displayName,
            Source = ModelSource.Static,
            FetchedUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Notes = note
        };

    public static IReadOnlyList<ModelCatalogEntry> All { get; } = new List<ModelCatalogEntry>
    {
        // OpenAI / ChatGPT
        Entry("OpenAI", "gpt-5.1", "GPT-5.1", "Familia de fronteira da OpenAI para raciocinio e codigo."),
        Entry("OpenAI", "gpt-5", "GPT-5", "Modelo de fronteira da OpenAI."),
        Entry("OpenAI", "gpt-5-mini", "GPT-5 mini", "Versao leve e mais barata da familia GPT-5."),
        Entry("OpenAI", "gpt-4.1", "GPT-4.1", "Boa janela de contexto e seguimento de instrucoes."),
        Entry("OpenAI", "gpt-4.1-mini", "GPT-4.1 mini", "Custo reduzido para tarefas simples."),
        Entry("OpenAI", "gpt-4o", "GPT-4o", "Modelo multimodal consolidado."),
        Entry("OpenAI", "gpt-4o-mini", "GPT-4o mini", "Custo muito baixo, bom para resumos."),
        Entry("OpenAI", "o3", "o3", "Raciocinio avancado."),
        Entry("OpenAI", "o4-mini", "o4-mini", "Raciocinio com custo reduzido."),

        // Anthropic / Claude Code
        Entry("Anthropic", "claude-sonnet-4-5", "Claude Sonnet 4.5", "Equilibrio entre qualidade e custo; usado pelo Claude Code."),
        Entry("Anthropic", "claude-opus-4-1", "Claude Opus 4.1", "Modelo mais forte da familia Claude 4."),
        Entry("Anthropic", "claude-haiku-4-5", "Claude Haiku 4.5", "Rapido e economico."),
        Entry("Anthropic", "claude-3-7-sonnet-latest", "Claude 3.7 Sonnet", "Geracao anterior, ainda disponivel."),
        Entry("Anthropic", "claude-3-5-haiku-latest", "Claude 3.5 Haiku", "Geracao anterior economica."),

        // DeepSeek
        Entry("DeepSeek", "deepseek-chat", "DeepSeek Chat (V3)", "Modelo geral, API compativel com OpenAI."),
        Entry("DeepSeek", "deepseek-reasoner", "DeepSeek Reasoner (R1)", "Raciocinio passo a passo, custo baixo."),
    };
}
