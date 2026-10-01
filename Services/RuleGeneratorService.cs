using System.Text.Json;
using AskMyBase.Data;
using AskMyBase.Models;
using AskMyBase.Services.Ai;
using AskMyBase.Services.Database;

namespace AskMyBase.Services;

public sealed class RuleImportResult
{
    public bool Ok { get; init; }
    public int Imported { get; init; }
    public string Message { get; init; } = string.Empty;
    public string RawResponse { get; init; } = string.Empty;
}

/// <summary>Resultado do resumo analitico da estrutura gerado pela IA.</summary>
public sealed class SchemaSummaryResult
{
    public bool Ok { get; init; }
    public string Summary { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}

/// <summary>
/// Cria regras configuraveis de tres formas: derivadas da estrutura do banco,
/// escritas pelo usuario e extraidas do codigo-fonte do projeto com apoio da IA.
/// </summary>
public sealed class RuleGeneratorService
{
    private readonly RuleRepository _rules;

    public RuleGeneratorService(RuleRepository rules) => _rules = rules;

    /// <summary>Gera e grava regras tecnicas a partir da estrutura do banco.</summary>
    public int GenerateFromSchema(DatabaseSchema schema, long connectionId)
    {
        var generated = BuildFromSchema(schema, connectionId);
        _rules.DeleteGenerated(connectionId, RuleSource.Schema);

        foreach (var rule in generated)
            _rules.Insert(rule);

        return generated.Count;
    }

    /// <summary>Monta as regras sem gravar (usado no preview).</summary>
    public static List<AnalysisRule> BuildFromSchema(DatabaseSchema schema, long connectionId)
    {
        var rules = new List<AnalysisRule>();

        // Regras globais, validas para todo o banco da conexao.
        rules.Add(New("Auditoria de campos de controle",
            "Verifique se as colunas de auditoria (criado_em, created_at, atualizado_em, updated_at, usuario/alterado_por) "
            + "estao preenchidas e coerentes: registros mais novos com data menor que os antigos indicam problema.",
            connectionId, string.Empty));

        rules.Add(New("Dados pessoais e LGPD",
            "Liste as colunas que armazenam dados pessoais (nome, cpf, cnpj, email, telefone, endereco, cartao) e aponte "
            + "riscos de exposicao, campos sem mascara ou armazenados em texto plano.",
            connectionId, string.Empty));

        rules.Add(New("Consistencia entre tabelas",
            "Avalie o relacionamento entre as tabelas pelo padrao de nomes (colunas terminadas em _id) e reporte possiveis "
            + "registros orfaos e tabelas sem chave primaria.",
            connectionId, string.Empty));

        foreach (var table in schema.Tables.Take(120))
        {
            var primaryKeys = table.Columns.Where(c => c.IsPrimaryKey).Select(c => c.Name).ToList();
            var required = table.Columns
                .Where(c => !c.IsNullable && !c.IsPrimaryKey)
                .Select(c => c.Name)
                .Take(12)
                .ToList();

            if (primaryKeys.Count > 0)
            {
                rules.Add(New($"Chave primaria de {table.FullName}",
                    $"Confirme que {string.Join(", ", primaryKeys)} em {table.FullName} nao possui valores nulos nem duplicados.",
                    connectionId, table.Name));
            }

            if (required.Count > 0)
            {
                rules.Add(New($"Obrigatoriedade em {table.FullName}",
                    $"Verifique registros com valores vazios ou nulos nas colunas obrigatorias de {table.FullName}: "
                    + string.Join(", ", required) + ".",
                    connectionId, table.Name));
            }

            var fkColumns = table.Columns
                .Where(c => !c.IsPrimaryKey && c.Name.EndsWith("id", StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Name)
                .Take(10)
                .ToList();

            if (fkColumns.Count > 0)
            {
                rules.Add(New($"Integridade referencial de {table.FullName}",
                    $"Para {table.FullName}, verifique se {string.Join(", ", fkColumns)} apontam para registros existentes "
                    + "(sem orfaos) e se nao ha valores negativos ou zerados quando nao fizer sentido.",
                    connectionId, table.Name));
            }

            var dateColumns = table.Columns
                .Where(c => LooksLike(c.Name, "data", "date", "dt_", "prazo", "venc", "periodo", "competencia")
                            || LooksLike(c.DataType, "date", "time", "timestamp"))
                .Select(c => c.Name)
                .Take(8)
                .ToList();

            if (dateColumns.Count > 0)
            {
                rules.Add(New($"Datas de {table.FullName}",
                    $"Valide as colunas de data de {table.FullName} ({string.Join(", ", dateColumns)}): nulos indevidos, "
                    + "datas no futuro, ordem incoerente (fim antes do inicio) e periodos fora do exercicio esperado.",
                    connectionId, table.Name));
            }

            var moneyColumns = table.Columns
                .Where(c => LooksLike(c.Name, "valor", "total", "preco", "saldo", "montante", "desconto", "imposto", "custo")
                            || LooksLike(c.DataType, "decimal", "numeric", "money"))
                .Select(c => c.Name)
                .Take(10)
                .ToList();

            if (moneyColumns.Count > 0)
            {
                rules.Add(New($"Valores monetarios de {table.FullName}",
                    $"Analise as colunas numericas de {table.FullName} ({string.Join(", ", moneyColumns)}): valores negativos "
                    + "inesperados, zerados, somatorios por periodo, divergencia entre total e soma das parcelas e outliers.",
                    connectionId, table.Name));
            }

            var statusColumns = table.Columns
                .Where(c => LooksLike(c.Name, "status", "situacao", "tipo", "categoria", "estado", "flag"))
                .Select(c => c.Name)
                .Take(8)
                .ToList();

            if (statusColumns.Count > 0)
            {
                rules.Add(New($"Dominio de valores de {table.FullName}",
                    $"Liste os valores distintos de {string.Join(", ", statusColumns)} em {table.FullName}, identifique "
                    + "variacoes de grafia, valores inesperados e registros com classificacao vazia.",
                    connectionId, table.Name));
            }

            var documentColumns = table.Columns
                .Where(c => LooksLike(c.Name, "cpf", "cnpj", "email", "telefone", "celular", "cep", "ie", "inscricao"))
                .Select(c => c.Name)
                .Take(8)
                .ToList();

            if (documentColumns.Count > 0)
            {
                rules.Add(New($"Formato de documentos de {table.FullName}",
                    $"Valide o formato e a consistencia de {string.Join(", ", documentColumns)} em {table.FullName}: "
                    + "digitos verificadores, mascaras, duplicidades e registros vazios.",
                    connectionId, table.Name));
            }
        }

        return rules;
    }

    /// <summary>
    /// Pede a IA um resumo analitico da estrutura lida do banco. O digest enviado ja
    /// inclui as chaves estrangeiras, portanto o resumo descreve os relacionamentos
    /// entre as tabelas e nao apenas a lista de tabelas e colunas.
    /// </summary>
    public async Task<SchemaSummaryResult> SummarizeSchemaAsync(AiProviderConfig provider, DatabaseSchema schema,
        string? model = null, CancellationToken cancellationToken = default)
    {
        if (schema.Tables.Count == 0)
            return new SchemaSummaryResult { Ok = false, Message = "A estrutura lida nao possui tabelas." };

        const string systemPrompt =
            "Voce e um arquiteto de dados senior, especializado em modelagem, auditoria e qualidade de bases "
            + "relacionais. Responda em portugues do Brasil, em Markdown, sem blocos de codigo.";

        var effective = CloneWithModel(provider, model);
        var client = AiClientFactory.Create(effective);

        var response = await client.CompleteAsync(effective, systemPrompt,
            AiPromptBuilder.BuildSchemaSummaryPrompt(schema), cancellationToken);

        if (!response.Ok)
            return new SchemaSummaryResult { Ok = false, Message = response.Error };

        var summary = response.Content.Trim();

        if (summary.Length == 0)
            return new SchemaSummaryResult { Ok = false, Message = "A IA nao retornou o resumo da estrutura." };

        return new SchemaSummaryResult
        {
            Ok = true,
            Summary = summary,
            Message = $"{effective.Display} ({effective.EffectiveModel}) resumiu a estrutura em {response.Detail}."
        };
    }

    /// <summary>
    /// Cria regras configuraveis a partir do resumo analitico da estrutura e, quando
    /// a pasta do projeto foi informada, tambem do codigo-fonte: a IA correlaciona a
    /// modelagem do banco com o que o sistema realmente valida.
    /// </summary>
    public async Task<RuleImportResult> GenerateFromAnalysisAsync(AiProviderConfig provider, string schemaSummary,
        string? sourceDigest, long connectionId, string? model = null, int maxRules = 25,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(schemaSummary))
            return new RuleImportResult { Ok = false, Message = "Gere o resumo da estrutura antes de criar as regras." };

        const string systemPrompt =
            "Voce e um engenheiro de dados senior especializado em regras de validacao e auditoria de bases "
            + "relacionais. Responda apenas com JSON valido, sem comentarios e sem blocos de codigo.";

        var digest = string.IsNullOrWhiteSpace(sourceDigest) ? null : sourceDigest;
        if (digest is { Length: > 400_000 })
            digest = digest[..400_000];

        return await ImportRulesAsync(CloneWithModel(provider, model), systemPrompt,
            AiPromptBuilder.BuildRuleExtractionPrompt(schemaSummary, digest, maxRules),
            connectionId, RuleSource.Schema,
            digest is null ? "da estrutura" : "da estrutura e do codigo-fonte", cancellationToken);
    }

    /// <summary>Extrai regras de negocio do codigo-fonte do projeto do usuario usando a IA escolhida.</summary>
    public async Task<RuleImportResult> GenerateFromSourceCodeAsync(AiProviderConfig provider, string sourceDigest,
        long connectionId, int maxRules = 25, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sourceDigest))
            return new RuleImportResult { Ok = false, Message = "Nenhum codigo-fonte foi lido. Selecione a pasta do projeto." };

        var digest = sourceDigest.Length > 400_000 ? sourceDigest[..400_000] : sourceDigest;

        const string systemPrompt =
            "Voce e um engenheiro de software senior especializado em extracao de regras de negocio. "
            + "Responda apenas com JSON valido, sem comentarios e sem blocos de codigo.";

        return await ImportRulesAsync(provider, systemPrompt,
            AiPromptBuilder.BuildSourceRuleExtractionPrompt(digest, maxRules),
            connectionId, RuleSource.SourceCode, "do codigo-fonte", cancellationToken);
    }

    /// <summary>
    /// Chama a IA, interpreta o array JSON devolvido e substitui as regras geradas
    /// daquela origem (estrutura ou codigo-fonte) pelas novas.
    /// </summary>
    private async Task<RuleImportResult> ImportRulesAsync(AiProviderConfig provider, string systemPrompt,
        string userPrompt, long connectionId, RuleSource source, string originLabel,
        CancellationToken cancellationToken)
    {
        var client = AiClientFactory.Create(provider);
        var response = await client.CompleteAsync(provider, systemPrompt, userPrompt, cancellationToken);

        if (!response.Ok)
            return new RuleImportResult { Ok = false, Message = response.Error, RawResponse = response.Content };

        var parsed = ParseRules(response.Content);
        if (parsed.Count == 0)
        {
            return new RuleImportResult
            {
                Ok = false,
                Message = "A IA nao retornou regras em formato reconhecivel.",
                RawResponse = response.Content
            };
        }

        _rules.DeleteGenerated(connectionId, source);

        var imported = 0;
        foreach (var candidate in parsed)
        {
            _rules.Insert(new AnalysisRule
            {
                Name = string.IsNullOrWhiteSpace(candidate.Name) ? $"Regra {originLabel}" : candidate.Name!.Trim(),
                ConnectionId = connectionId,
                TableName = candidate.Table?.Trim() ?? string.Empty,
                RuleType = RuleType.Configured,
                Source = source,
                Prompt = candidate.Prompt?.Trim() ?? string.Empty,
                IsEnabled = true
            });

            imported++;
        }

        return new RuleImportResult
        {
            Ok = true,
            Imported = imported,
            Message = $"{imported} regra(s) importada(s) {originLabel}.",
            RawResponse = response.Content
        };
    }

    private static AiProviderConfig CloneWithModel(AiProviderConfig config, string? model)
    {
        var clone = new AiProviderConfig
        {
            Id = config.Id,
            Kind = config.Kind,
            DisplayName = config.DisplayName,
            ApiKey = config.ApiKey,
            BaseUrl = config.BaseUrl,
            DefaultModel = config.DefaultModel,
            Mode = config.Mode,
            MaxTokens = config.MaxTokens,
            Temperature = config.Temperature,
            IsActive = config.IsActive
        };

        if (!string.IsNullOrWhiteSpace(model))
            clone.DefaultModel = model.Trim();

        return clone;
    }

    /// <summary>Item retornado pela IA ao extrair regras do codigo-fonte.</summary>
    public sealed class RuleCandidate
    {
        public string? Name { get; set; }
        public string? Table { get; set; }
        public string? Prompt { get; set; }
    }

    /// <summary>Extrai o array JSON da resposta, tolerando texto extra ou cercas de codigo.</summary>
    public static List<RuleCandidate> ParseRules(string content)
    {
        var result = new List<RuleCandidate>();

        if (string.IsNullOrWhiteSpace(content))
            return result;

        var start = content.IndexOf('[');
        var end = content.LastIndexOf(']');

        if (start < 0 || end <= start)
            return result;

        var json = content.Substring(start, end - start + 1);

        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var parsed = JsonSerializer.Deserialize<List<RuleCandidate>>(json, options);

            if (parsed is not null)
                result.AddRange(parsed.Where(r => !string.IsNullOrWhiteSpace(r.Prompt)));
        }
        catch (JsonException)
        {
            // Tenta linha a linha, caso a IA tenha quebrado o array.
            foreach (var line in json.Split('\n'))
            {
                var trimmed = line.Trim().TrimEnd(',');
                if (!trimmed.StartsWith('{'))
                    continue;

                try
                {
                    var single = JsonSerializer.Deserialize<RuleCandidate>(trimmed,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (single is not null && !string.IsNullOrWhiteSpace(single.Prompt))
                        result.Add(single);
                }
                catch (JsonException)
                {
                    // Ignora linhas invalidas.
                }
            }
        }

        return result;
    }

    private static bool LooksLike(string value, params string[] tokens)
        => tokens.Any(token => value.Contains(token, StringComparison.OrdinalIgnoreCase));

    private static AnalysisRule New(string name, string prompt, long connectionId, string table)
        => new()
        {
            Name = name,
            Prompt = prompt,
            TableName = table,
            ConnectionId = connectionId,
            RuleType = RuleType.Configured,
            Source = RuleSource.Schema,
            IsEnabled = true,
            CreatedUtc = DateTime.UtcNow
        };
}
