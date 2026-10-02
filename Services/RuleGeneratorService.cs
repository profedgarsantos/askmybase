using System.Globalization;
using System.Text;
using System.Text.Json;
using AskMyBase.Core;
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
            + "de dados, relacionais ou NoSQL (MongoDB/Firestore). Responda em portugues do Brasil, em Markdown, sem blocos de codigo.";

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
        long connectionId, string? model = null, int maxRules = 25,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sourceDigest))
            return new RuleImportResult { Ok = false, Message = "Nenhum codigo-fonte foi lido. Selecione a pasta do projeto." };

        var digest = sourceDigest.Length > 400_000 ? sourceDigest[..400_000] : sourceDigest;

        const string systemPrompt =
            "Voce e um engenheiro de software senior especializado em extracao de regras de negocio. "
            + "Responda apenas com JSON valido, sem comentarios e sem blocos de codigo.";

        return await ImportRulesAsync(CloneWithModel(provider, model), systemPrompt,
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
            var preview = response.Content.Length > 4000 ? response.Content[..4000] : response.Content;
            AppPaths.Log("Regras (" + originLabel + "): resposta da IA nao reconhecida. Trecho: " + preview);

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

    /// <summary>
    /// Extrai as regras do array JSON devolvido pela IA, tolerando texto extra,
    /// cercas de codigo, virgulas finais, comentarios, campos com nomes alternativos
    /// (em portugues) e respostas truncadas.
    /// </summary>
    public static List<RuleCandidate> ParseRules(string content)
    {
        var result = new List<RuleCandidate>();

        if (string.IsNullOrWhiteSpace(content))
            return result;

        // Percorre cada array balanceado da resposta (o primeiro "[" pode estar no
        // texto, antes das cercas de codigo) e fica com o primeiro que virar regras.
        foreach (var json in ExtractJsonArrays(content))
        {
            if (TryReadArray(json, result) && result.Count > 0)
                return result;

            result.Clear();
        }

        // Ultimo recurso: objetos soltos, quando a IA quebra ou trunca o array.
        foreach (var jsonObject in ExtractJsonObjects(content))
        {
            try
            {
                using var document = JsonDocument.Parse(jsonObject, PermissiveJsonOptions);
                AddCandidate(result, document.RootElement);
            }
            catch (JsonException)
            {
                // Ignora trechos invalidos.
            }
        }

        return result;
    }

    private static readonly JsonDocumentOptions PermissiveJsonOptions = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip
    };

    private static bool TryReadArray(string json, List<RuleCandidate> result)
    {
        try
        {
            using var document = JsonDocument.Parse(json, PermissiveJsonOptions);

            if (document.RootElement.ValueKind != JsonValueKind.Array)
                return false;

            foreach (var element in document.RootElement.EnumerateArray())
                AddCandidate(result, element);

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>Converte um item do array (objeto ou texto) em uma regra, quando reconhecivel.</summary>
    private static void AddCandidate(List<RuleCandidate> result, JsonElement element)
    {
        // A IA as vezes devolve so o texto da regra, sem objeto.
        if (element.ValueKind == JsonValueKind.String)
        {
            var text = element.GetString();

            if (!string.IsNullOrWhiteSpace(text))
                result.Add(new RuleCandidate { Prompt = text.Trim() });

            return;
        }

        if (element.ValueKind != JsonValueKind.Object)
            return;

        string? name = null;
        string? table = null;
        string? prompt = null;

        foreach (var property in element.EnumerateObject())
        {
            var value = property.Value.ValueKind == JsonValueKind.String
                ? property.Value.GetString()
                : property.Value.ValueKind is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False
                    ? property.Value.ToString()
                    : null;

            if (string.IsNullOrWhiteSpace(value))
                continue;

            switch (NormalizeField(property.Name))
            {
                case "name" or "nome" or "title" or "titulo" or "regra" or "rule":
                    name ??= value;
                    break;

                case "table" or "tabela" or "entidade" or "entity" or "collection" or "colecao":
                    table ??= value;
                    break;

                case "prompt" or "instrucao" or "instruction" or "validacao" or "validation"
                    or "descricao" or "description" or "texto" or "text" or "conteudo":
                    prompt ??= value;
                    break;
            }
        }

        if (!string.IsNullOrWhiteSpace(prompt))
            result.Add(new RuleCandidate
            {
                Name = name?.Trim(),
                Table = table?.Trim(),
                Prompt = prompt.Trim()
            });
    }

    /// <summary>Normaliza o nome do campo: sem acentos, minusculo e sem separadores.</summary>
    private static string NormalizeField(string name)
    {
        var builder = new StringBuilder(name.Length);

        foreach (var ch in name.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsLetterOrDigit(ch))
                builder.Append(char.ToLowerInvariant(ch));
        }

        return builder.ToString();
    }

    /// <summary>Devolve cada array JSON balanceado encontrado na resposta.</summary>
    private static IEnumerable<string> ExtractJsonArrays(string content)
    {
        for (var i = 0; i < content.Length; i++)
        {
            if (content[i] != '[')
                continue;

            var array = ReadBalanced(content, i, '[', ']');

            if (array is not null)
                yield return array;
        }
    }

    /// <summary>Devolve cada objeto JSON balanceado encontrado na resposta.</summary>
    private static IEnumerable<string> ExtractJsonObjects(string content)
    {
        for (var i = 0; i < content.Length; i++)
        {
            if (content[i] != '{')
                continue;

            var jsonObject = ReadBalanced(content, i, '{', '}');

            if (jsonObject is not null)
                yield return jsonObject;
        }
    }

    /// <summary>Le o trecho balanceado a partir da abertura, respeitando strings e escapes.</summary>
    private static string? ReadBalanced(string content, int start, char open, char close)
    {
        var depth = 0;
        var inString = false;
        var escaped = false;

        for (var i = start; i < content.Length; i++)
        {
            var ch = content[i];

            if (inString)
            {
                if (escaped)
                    escaped = false;
                else if (ch == '\\')
                    escaped = true;
                else if (ch == '"')
                    inString = false;

                continue;
            }

            if (ch == '"')
            {
                inString = true;
                continue;
            }

            if (ch == open)
                depth++;
            else if (ch == close && --depth == 0)
                return content.Substring(start, i - start + 1);
        }

        return null;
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
