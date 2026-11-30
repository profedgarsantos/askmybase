using AskMyBase.Models;
using Microsoft.EntityFrameworkCore;

namespace AskMyBase.Data;

/// <summary>Conexoes (servidores) cadastradas pelo usuario.</summary>
public sealed class ConnectionRepository
{
    private readonly AppDatabase _db;

    public ConnectionRepository(AppDatabase db) => _db = db;

    public List<ConnectionProfile> GetAll(string? filter = null)
    {
        using var context = _db.CreateContext();

        var all = context.Connections
            .OrderBy(c => c.Name)
            .ToList();

        if (string.IsNullOrWhiteSpace(filter))
            return all;

        return all
            .Where(c => c.Name.Contains(filter!, StringComparison.OrdinalIgnoreCase)
                        || c.Host.Contains(filter!, StringComparison.OrdinalIgnoreCase)
                        || c.DatabasesDisplay.Contains(filter!, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public ConnectionProfile? Get(long id)
    {
        using var context = _db.CreateContext();
        return context.Connections.FirstOrDefault(c => c.Id == id);
    }

    public long Insert(ConnectionProfile profile)
    {
        profile.CreatedUtc = DateTime.UtcNow;
        profile.UpdatedUtc = profile.CreatedUtc;

        using var context = _db.CreateContext();
        context.Connections.Add(profile);
        context.SaveChanges();

        return profile.Id;
    }

    public void Update(ConnectionProfile profile)
    {
        profile.UpdatedUtc = DateTime.UtcNow;

        using var context = _db.CreateContext();
        context.Connections.Update(profile);
        context.SaveChanges();
    }

    /// <summary>Remove a conexao e tudo que depende dela (regras e perguntas).</summary>
    public void Delete(long id)
    {
        using var context = _db.CreateContext();

        context.Rules.Where(r => r.ConnectionId == id).ExecuteDelete();
        context.Questions.Where(q => q.ConnectionId == id).ExecuteDelete();
        context.Connections.Where(c => c.Id == id).ExecuteDelete();
    }

    public void UpdateTestResult(long id, bool ok, string message)
    {
        using var context = _db.CreateContext();

        var profile = context.Connections.FirstOrDefault(c => c.Id == id);

        if (profile is null)
            return;

        profile.LastTestUtc = DateTime.UtcNow;
        profile.LastTestOk = ok;
        profile.LastTestMessage = message;

        context.SaveChanges();
    }
}

public sealed class AiProviderRepository
{
    /// <summary>Chave da configuracao que guarda o provedor padrao das telas de analise.</summary>
    private const string DefaultProviderKey = "Ai.DefaultProviderId";

    /// <summary>Chave da configuracao que guarda o modelo padrao das telas de analise.</summary>
    private const string DefaultModelKey = "Ai.DefaultModel";

    private readonly AppDatabase _db;

    public AiProviderRepository(AppDatabase db) => _db = db;

    /// <summary>Garante que os tres provedores embutidos existam (Claude Code, ChatGPT e DeepSeek).</summary>
    public void EnsureSeeded()
    {
        using var context = _db.CreateContext();

        var existing = context.AiProviders.Select(p => p.Kind).ToList();

        foreach (AiProviderKind kind in AiProviderInfo.Seeded)
        {
            if (existing.Contains(kind))
                continue;

            context.AiProviders.Add(new AiProviderConfig
            {
                Kind = kind,
                DisplayName = AiProviderInfo.Display(kind),
                BaseUrl = AiProviderInfo.DefaultBaseUrl(kind),
                DefaultModel = AiProviderInfo.DefaultModel(kind),
                Mode = AiInvocationMode.Api,
                MaxTokens = 4096,
                Temperature = 0.2,
                IsActive = true,
                UpdatedUtc = DateTime.UtcNow
            });
        }

        context.SaveChanges();
    }

    public List<AiProviderConfig> GetAll()
    {
        using var context = _db.CreateContext();
        return context.AiProviders.OrderBy(p => p.Id).ToList();
    }

    public AiProviderConfig? GetByKind(AiProviderKind kind)
    {
        using var context = _db.CreateContext();
        return context.AiProviders.FirstOrDefault(p => p.Kind == kind);
    }

    public AiProviderConfig? Get(long id)
    {
        using var context = _db.CreateContext();
        return context.AiProviders.FirstOrDefault(p => p.Id == id);
    }

    /// <summary>Cadastra um provedor novo (usado pelos provedores personalizados).</summary>
    public long Insert(AiProviderConfig config)
    {
        config.UpdatedUtc = DateTime.UtcNow;

        using var context = _db.CreateContext();
        context.AiProviders.Add(config);
        context.SaveChanges();

        return config.Id;
    }

    public void Save(AiProviderConfig config)
    {
        config.UpdatedUtc = DateTime.UtcNow;

        using var context = _db.CreateContext();
        context.AiProviders.Update(config);
        context.SaveChanges();
    }

    /// <summary>Remove o provedor e, se ele era o padrao, limpa a selecao padrao.</summary>
    public void Delete(long id)
    {
        using var context = _db.CreateContext();
        context.AiProviders.Where(p => p.Id == id).ExecuteDelete();

        if (GetDefaultProviderId() == id)
            SetDefault(null, string.Empty);
    }

    /// <summary>
    /// Provedores liberados para as telas de analise: ativos e, no modo API, com a
    /// chave cadastrada. O teste de chamada e opcional (apenas diagnostico).
    /// </summary>
    public List<AiProviderConfig> GetReady()
        => GetAll().Where(p => p.IsReady).ToList();

    /// <summary>Id do provedor padrao, ou nulo quando nenhum foi escolhido.</summary>
    public long? GetDefaultProviderId()
        => long.TryParse(_db.GetSetting(DefaultProviderKey), out var id) ? id : null;

    /// <summary>Modelo padrao escolhido para o provedor padrao.</summary>
    public string GetDefaultModel() => _db.GetSetting(DefaultModelKey) ?? string.Empty;

    /// <summary>Define (ou limpa, com id nulo) o provedor e o modelo padrao das telas.</summary>
    public void SetDefault(long? providerId, string model)
    {
        _db.SetSetting(DefaultProviderKey, providerId?.ToString() ?? string.Empty);
        _db.SetSetting(DefaultModelKey, providerId is null ? string.Empty : model ?? string.Empty);
    }

    /// <summary>Indice do provedor padrao na lista informada (-1 quando nao houver).</summary>
    public int IndexOfDefault(IReadOnlyList<AiProviderConfig> providers)
    {
        var id = GetDefaultProviderId();

        if (id is null)
            return -1;

        for (var i = 0; i < providers.Count; i++)
            if (providers[i].Id == id)
                return i;

        return -1;
    }

    /// <summary>Modelo a usar: o padrao das telas quando for o provedor padrao, senao o do provedor.</summary>
    public string ModelFor(AiProviderConfig provider)
    {
        var model = GetDefaultModel();

        return provider.Id == GetDefaultProviderId() && !string.IsNullOrWhiteSpace(model)
            ? model
            : provider.EffectiveModel;
    }

    /// <summary>Grava apenas o resultado do teste de chamada, sem alterar as demais configuracoes.</summary>
    public void SaveTestResult(long id, bool ok, string message)
    {
        using var context = _db.CreateContext();

        var provider = context.AiProviders.FirstOrDefault(p => p.Id == id);

        if (provider is null)
            return;

        provider.LastTestUtc = DateTime.UtcNow;
        provider.LastTestOk = ok;
        provider.LastTestMessage = message;

        context.SaveChanges();
    }
}

/// <summary>Regras de analise: sempre vinculadas a uma conexao (servidor).</summary>
public sealed class RuleRepository
{
    private readonly AppDatabase _db;

    public RuleRepository(AppDatabase db) => _db = db;

    public List<AnalysisRule> GetAll()
    {
        using var context = _db.CreateContext();
        return context.Rules.OrderBy(r => r.Name).ToList();
    }

    public List<AnalysisRule> GetByConnection(long connectionId)
    {
        using var context = _db.CreateContext();
        return context.Rules
            .Where(r => r.ConnectionId == connectionId)
            .OrderBy(r => r.Name)
            .ToList();
    }

    public long Insert(AnalysisRule rule)
    {
        using var context = _db.CreateContext();
        context.Rules.Add(rule);
        context.SaveChanges();

        return rule.Id;
    }

    public void Update(AnalysisRule rule)
    {
        using var context = _db.CreateContext();
        context.Rules.Update(rule);
        context.SaveChanges();
    }

    public void Delete(long id)
    {
        using var context = _db.CreateContext();
        context.Rules.Where(r => r.Id == id).ExecuteDelete();
    }

    /// <summary>Remove regras geradas automaticamente para evitar duplicidade ao regerar.</summary>
    public void DeleteGenerated(long connectionId, RuleSource source)
    {
        using var context = _db.CreateContext();
        context.Rules
            .Where(r => r.ConnectionId == connectionId && r.Source == source)
            .ExecuteDelete();
    }

    public int CountBySource(long connectionId, RuleSource source)
    {
        using var context = _db.CreateContext();
        return context.Rules.Count(r => r.ConnectionId == connectionId && r.Source == source);
    }
}

/// <summary>Perguntas enviadas a IA: sempre vinculadas a uma conexao (servidor).</summary>
public sealed class QuestionRepository
{
    private readonly AppDatabase _db;

    public QuestionRepository(AppDatabase db) => _db = db;

    public List<AnalysisQuestion> GetByConnection(long connectionId)
    {
        using var context = _db.CreateContext();
        return context.Questions
            .Where(q => q.ConnectionId == connectionId)
            .OrderBy(q => q.SortOrder)
            .ThenBy(q => q.Name)
            .ToList();
    }

    public long Insert(AnalysisQuestion question)
    {
        using var context = _db.CreateContext();
        context.Questions.Add(question);
        context.SaveChanges();

        return question.Id;
    }

    public void Update(AnalysisQuestion question)
    {
        using var context = _db.CreateContext();
        context.Questions.Update(question);
        context.SaveChanges();
    }

    public void Delete(long id)
    {
        using var context = _db.CreateContext();
        context.Questions.Where(q => q.Id == id).ExecuteDelete();
    }
}

public sealed class ModelCatalogRepository
{
    private readonly AppDatabase _db;

    public ModelCatalogRepository(AppDatabase db) => _db = db;

    public List<ModelCatalogEntry> GetAll()
    {
        using var context = _db.CreateContext();
        return context.ModelCatalog
            .OrderBy(e => e.Provider)
            .ThenByDescending(e => e.IsNew)
            .ThenByDescending(e => e.ReleasedUtc)
            .ThenBy(e => e.ModelId)
            .ToList();
    }

    public int Count()
    {
        using var context = _db.CreateContext();
        return context.ModelCatalog.Count();
    }

    public void Upsert(IEnumerable<ModelCatalogEntry> entries)
    {
        using var context = _db.CreateContext();

        foreach (var entry in entries)
        {
            var current = context.ModelCatalog
                .FirstOrDefault(e => e.Provider == entry.Provider && e.ModelId == entry.ModelId);

            if (current is null)
            {
                context.ModelCatalog.Add(entry);
                continue;
            }

            current.DisplayName = entry.DisplayName;
            current.ContextLength = entry.ContextLength;
            current.ReleasedUtc = entry.ReleasedUtc ?? current.ReleasedUtc;
            current.Source = entry.Source;
            current.FetchedUtc = entry.FetchedUtc;
            current.IsNew = entry.IsNew;
            current.Notes = entry.Notes;

            // A API de modelos nao informa essa capacidade; nesse caso preserva o valor
            // ja descoberto pelo catalogo publico ou por uma chamada real.
            if (entry.SupportsTemperature is not null)
                current.SupportsTemperature = entry.SupportsTemperature;
        }

        context.SaveChanges();
    }

    /// <summary>
    /// Grava a capacidade de "temperature" descoberta em uma chamada real, para que
    /// as proximas chamadas omitam o parametro e o editor desative o campo.
    /// </summary>
    public void SetTemperatureSupport(string provider, string modelId, bool supported)
    {
        using var context = _db.CreateContext();

        var entry = context.ModelCatalog
            .FirstOrDefault(e => e.Provider == provider && e.ModelId == modelId);

        if (entry is null || entry.SupportsTemperature == supported)
            return;

        entry.SupportsTemperature = supported;
        context.SaveChanges();
    }

    /// <summary>Marca como novo tudo que foi lancado nos ultimos <paramref name="days"/> dias.</summary>
    public void RefreshNewFlags(int days = 90)
    {
        var threshold = DateTime.UtcNow.AddDays(-days);

        using var context = _db.CreateContext();
        var entries = context.ModelCatalog.ToList();

        foreach (var entry in entries)
            entry.IsNew = entry.ReleasedUtc is not null && entry.ReleasedUtc >= threshold;

        context.SaveChanges();
    }

    /// <summary>Remove do catalogo os modelos de provedores fora da lista informada.</summary>
    public int DeleteProvidersExcept(IEnumerable<string> keep)
    {
        var allowed = keep.ToHashSet(StringComparer.OrdinalIgnoreCase);

        using var context = _db.CreateContext();

        var removals = context.ModelCatalog
            .ToList()
            .Where(e => !allowed.Contains(e.Provider))
            .ToList();

        if (removals.Count == 0)
            return 0;

        context.ModelCatalog.RemoveRange(removals);
        context.SaveChanges();

        return removals.Count;
    }

    /// <summary>
    /// Remove, apenas nos provedores informados, identificadores que nao sao nativos:
    /// ids no formato de agregador ("anthropic/claude-...") ou de variante (":batch",
    /// ":free") nao existem nas APIs diretas da OpenAI, Anthropic e DeepSeek e nao
    /// podem ser chamados. Os provedores personalizados sao poupados, porque muitos
    /// usam ids com barra (ex.: agregadores).
    /// </summary>
    public int DeleteNonNativeIds(IEnumerable<string> providers)
    {
        var scoped = providers.ToHashSet(StringComparer.OrdinalIgnoreCase);

        using var context = _db.CreateContext();

        var removals = context.ModelCatalog
            .ToList()
            .Where(e => scoped.Contains(e.Provider))
            .Where(e => e.ModelId.Contains('/') || e.ModelId.Contains(':'))
            .ToList();

        if (removals.Count == 0)
            return 0;

        context.ModelCatalog.RemoveRange(removals);
        context.SaveChanges();

        return removals.Count;
    }
}

public sealed class AnalysisRunRepository
{
    private readonly AppDatabase _db;

    public AnalysisRunRepository(AppDatabase db) => _db = db;

    public long Insert(AnalysisRun run)
    {
        using var context = _db.CreateContext();
        context.AnalysisRuns.Add(run);
        context.SaveChanges();

        return run.Id;
    }

    public List<AnalysisRun> GetRecent(int take = 50)
    {
        using var context = _db.CreateContext();
        return context.AnalysisRuns
            .OrderByDescending(r => r.Id)
            .Take(take)
            .ToList();
    }
}
