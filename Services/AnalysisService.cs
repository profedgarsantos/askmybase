using AskMyBase.Data;
using AskMyBase.Models;
using AskMyBase.Services.Ai;
using AskMyBase.Services.Database;
using System.Text;

namespace AskMyBase.Services;

public sealed class AnalysisRequest
{
    public ConnectionProfile Connection { get; set; } = new();
    public AiProviderConfig Provider { get; set; } = new();
    public string Model { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public DatabaseSchema? Schema { get; set; }
    public List<AnalysisRule> Rules { get; set; } = new();
    public List<AnalysisQuestion> Questions { get; set; } = new();
    public string? SourceCodeDigest { get; set; }
    public bool IncludeSamples { get; set; } = true;
    public int SampleRows { get; set; } = 5;
    public int MaxSampleTables { get; set; } = 10;
    public List<string> TableFilter { get; set; } = new();
    public string? ExtraInstructions { get; set; }
}

public sealed class AnalysisOutcome
{
    public bool Ok { get; init; }
    public string Content { get; init; } = string.Empty;
    public string Error { get; init; } = string.Empty;
    public long ElapsedMs { get; init; }
    public string SystemPrompt { get; init; } = string.Empty;
    public string UserPrompt { get; init; } = string.Empty;
    public DatabaseSchema? Schema { get; init; }
    public AnalysisRun? Run { get; init; }
}

/// <summary>
/// Resultado do fluxo "pergunta -> SQL -> execucao -> resposta da IA", usado pela
/// tela de Perguntas para gravar SQL gerado e resposta em cada conexao.
/// </summary>
public sealed class AskOutcome
{
    public bool Ok { get; init; }
    public string Error { get; init; } = string.Empty;
    public string Sql { get; init; } = string.Empty;
    public string Data { get; init; } = string.Empty;
    public string Answer { get; init; } = string.Empty;
    public long ElapsedMs { get; init; }
    public string ProviderName { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public DatabaseSchema? Schema { get; init; }
}

/// <summary>Orquestra: le estrutura, coleta amostras, monta o prompt, chama a IA e grava o resultado.</summary>
public sealed class AnalysisService
{
    private readonly AnalysisRunRepository _runs;
    private readonly DatabaseConnectorFactory _connectors;

    public AnalysisService(AnalysisRunRepository runs, DatabaseConnectorFactory connectors)
    {
        _runs = runs;
        _connectors = connectors;
    }

    public async Task<DatabaseSchema> ReadSchemaAsync(ConnectionProfile connection,
        CancellationToken cancellationToken = default)
        => await _connectors.For(connection).ReadSchemaAsync(connection, cancellationToken);

    public async Task<List<SampleBlock>> CollectSamplesAsync(AnalysisRequest request,
        Action<string>? progress, CancellationToken cancellationToken)
    {
        var connector = _connectors.For(request.Connection);
        var schema = request.Schema ?? await connector.ReadSchemaAsync(request.Connection, cancellationToken);
        var samples = new List<SampleBlock>();

        var tables = schema.Tables.AsEnumerable();

        if (request.TableFilter.Count > 0)
        {
            tables = tables.Where(t => request.TableFilter.Any(f =>
                t.Name.Equals(f, StringComparison.OrdinalIgnoreCase) || t.FullName.Equals(f, StringComparison.OrdinalIgnoreCase)));
        }

        var selected = tables
            .OrderByDescending(t => t.RowCount ?? 0)
            .Take(Math.Max(1, request.MaxSampleTables))
            .ToList();

        foreach (var table in selected)
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress?.Invoke($"Lendo amostra de {table.FullName}...");

            var result = await connector.ReadSampleAsync(request.Connection, table, Math.Max(1, request.SampleRows),
                cancellationToken);

            if (!result.Ok)
                continue;

            samples.Add(new SampleBlock
            {
                Table = table.FullName,
                Columns = result.Columns,
                Rows = result.Rows,
                Truncated = result.Truncated
            });
        }

        return samples;
    }

    public async Task<AnalysisOutcome> RunAsync(AnalysisRequest request, Action<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var schema = request.Schema;

        try
        {
            if (schema is null)
            {
                progress?.Invoke("Lendo estrutura do banco...");
                schema = await ReadSchemaAsync(request.Connection, cancellationToken);
            }

            var samples = new List<SampleBlock>();
            if (request.IncludeSamples)
            {
                progress?.Invoke("Coletando amostras de dados...");
                samples = await CollectSamplesAsync(new AnalysisRequest
                {
                    Connection = request.Connection,
                    Schema = schema,
                    SampleRows = request.SampleRows,
                    MaxSampleTables = request.MaxSampleTables,
                    TableFilter = request.TableFilter
                }, progress, cancellationToken);
            }

            var provider = CloneWithModel(request.Provider, request.Model);

            var systemPrompt = AiPromptBuilder.BuildSystemPrompt(request.Rules, request.ExtraInstructions, request.Connection.Kind);
            var userPrompt = AiPromptBuilder.BuildUserPrompt(request.Question, schema, samples,
                request.SourceCodeDigest, request.Questions);

            progress?.Invoke($"{provider.Display} ({provider.EffectiveModel}) processando...");

            var client = AiClientFactory.Create(provider);
            var response = await client.CompleteAsync(provider, systemPrompt, userPrompt, cancellationToken);

            var resultText = response.Ok ? response.Content : string.Empty;

            var run = new AnalysisRun
            {
                ConnectionId = request.Connection.Id == 0 ? null : request.Connection.Id,
                ConnectionName = request.Connection.Name,
                ProviderId = request.Provider.Id == 0 ? null : request.Provider.Id,
                ProviderName = provider.Display,
                Model = provider.EffectiveModel,
                Question = request.Question,
                SchemaDigest = schema?.Summary ?? string.Empty,
                RulesDigest = string.Join("; ", request.Rules.Where(r => r.IsEnabled).Select(r => r.Name)),
                ResultText = resultText,
                ElapsedMs = response.ElapsedMs,
                Success = response.Ok,
                ErrorMessage = response.Error,
                CreatedUtc = DateTime.UtcNow
            };

            try
            {
                _runs.Insert(run);
            }
            catch (Exception ex)
            {
                AppPathsLog("Falha ao gravar o historico da analise: " + ex.Message);
            }

            return new AnalysisOutcome
            {
                Ok = response.Ok,
                Content = resultText,
                Error = response.Error,
                ElapsedMs = response.ElapsedMs,
                SystemPrompt = systemPrompt,
                UserPrompt = userPrompt,
                Schema = schema,
                Run = run
            };
        }
        catch (Exception ex)
        {
            return new AnalysisOutcome { Ok = false, Error = ex.Message, Schema = schema };
        }
    }

    /// <summary>
    /// Fluxo completo de uma pergunta salva: a IA gera o SQL a partir da pergunta e
    /// das regras da conexao, o SQL e executado no banco e a IA responde com base
    /// no resultado. Espelha a logica da tela de analises do RodrigoContabil.
    /// </summary>
    public async Task<AskOutcome> AskAsync(AnalysisRequest request, Action<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var provider = CloneWithModel(request.Provider, request.Model);
        var schema = request.Schema;

        try
        {
            if (schema is null)
            {
                progress?.Invoke("Lendo estrutura do banco...");
                schema = await ReadSchemaAsync(request.Connection, cancellationToken);
            }

            var samples = new List<SampleBlock>();

            if (request.IncludeSamples)
            {
                progress?.Invoke("Coletando amostras de dados...");
                samples = await CollectSamplesAsync(new AnalysisRequest
                {
                    Connection = request.Connection,
                    Schema = schema,
                    SampleRows = request.SampleRows,
                    MaxSampleTables = request.MaxSampleTables,
                    TableFilter = request.TableFilter
                }, progress, cancellationToken);
            }

            var connector = _connectors.For(request.Connection);
            var client = AiClientFactory.Create(provider);

            // Bancos NoSQL (MongoDB/Firestore) nao usam SQL: a IA responde diretamente
            // a partir da estrutura, das amostras de documentos e das regras.
            if (!connector.SupportsSql)
            {
                progress?.Invoke($"Consultando {provider.Display} ({provider.EffectiveModel}) sobre a estrutura...");

                var noSqlSystem = AiPromptBuilder.BuildNoSqlSystemPrompt(request.Rules, request.ExtraInstructions);
                var noSqlUser = AiPromptBuilder.BuildNoSqlUserPrompt(request.Question, schema, samples, request.SourceCodeDigest);
                var noSqlResponse = await client.CompleteAsync(provider, noSqlSystem, noSqlUser, cancellationToken);

                WriteRun(request, provider, schema, noSqlResponse.Ok,
                    noSqlResponse.Ok ? noSqlResponse.Content : string.Empty, noSqlResponse.Error, noSqlResponse.ElapsedMs);

                return new AskOutcome
                {
                    Ok = noSqlResponse.Ok,
                    Error = noSqlResponse.Error,
                    Sql = string.Empty,
                    Data = $"{DatabaseKindInfo.Display(request.Connection.Kind)} nao usa SQL: a resposta foi gerada "
                        + "pela IA com a estrutura, as amostras de documentos e as regras da conexao.",
                    Answer = noSqlResponse.Ok ? noSqlResponse.Content : string.Empty,
                    ElapsedMs = noSqlResponse.ElapsedMs,
                    ProviderName = provider.Display,
                    Model = provider.EffectiveModel,
                    Schema = schema
                };
            }

            progress?.Invoke($"Gerando SQL com {provider.Display} ({provider.EffectiveModel})...");

            var sqlSystem = AiPromptBuilder.BuildSqlSystemPrompt(request.Rules, request.ExtraInstructions);
            var sqlUser = AiPromptBuilder.BuildSqlUserPrompt(request.Question, schema, samples, request.SourceCodeDigest);
            var sqlResponse = await client.CompleteAsync(provider, sqlSystem, sqlUser, cancellationToken);

            if (!sqlResponse.Ok)
                return new AskOutcome { Ok = false, Error = sqlResponse.Error, ElapsedMs = sqlResponse.ElapsedMs, Schema = schema };

            var sql = CleanSql(sqlResponse.Content);
            var data = string.Empty;

            if (string.IsNullOrWhiteSpace(sql))
            {
                data = "(nenhuma consulta de leitura foi gerada)";
            }
            else
            {
                progress?.Invoke("Executando a consulta no banco...");
                var query = await connector.RunQueryAsync(request.Connection, sql, 200, cancellationToken);
                data = query.Ok ? FormatResult(query) : "Erro ao executar a consulta: " + query.Message;
            }

            progress?.Invoke($"Analisando o resultado com {provider.Display}...");

            var answerSystem = AiPromptBuilder.BuildSystemPrompt(request.Rules, request.ExtraInstructions, request.Connection.Kind);
            var answerUser = AiPromptBuilder.BuildAnswerPrompt(request.Question, sql, data, request.Connection.Kind);
            var answerResponse = await client.CompleteAsync(provider, answerSystem, answerUser, cancellationToken);

            var elapsed = sqlResponse.ElapsedMs + answerResponse.ElapsedMs;

            WriteRun(request, provider, schema, answerResponse.Ok,
                answerResponse.Ok ? answerResponse.Content : string.Empty, answerResponse.Error, elapsed);

            return new AskOutcome
            {
                Ok = answerResponse.Ok,
                Error = answerResponse.Error,
                Sql = sql,
                Data = data,
                Answer = answerResponse.Ok ? answerResponse.Content : string.Empty,
                ElapsedMs = elapsed,
                ProviderName = provider.Display,
                Model = provider.EffectiveModel,
                Schema = schema
            };
        }
        catch (Exception ex)
        {
            return new AskOutcome { Ok = false, Error = ex.Message, Schema = schema };
        }
    }

    /// <summary>Grava o historico da analise, sem interromper o fluxo em caso de falha.</summary>
    private void WriteRun(AnalysisRequest request, AiProviderConfig provider, DatabaseSchema? schema,
        bool ok, string resultText, string error, long elapsedMs)
    {
        try
        {
            _runs.Insert(new AnalysisRun
            {
                ConnectionId = request.Connection.Id == 0 ? null : request.Connection.Id,
                ConnectionName = request.Connection.Name,
                ProviderId = request.Provider.Id == 0 ? null : request.Provider.Id,
                ProviderName = provider.Display,
                Model = provider.EffectiveModel,
                Question = request.Question,
                SchemaDigest = schema?.Summary ?? string.Empty,
                RulesDigest = string.Join("; ", request.Rules.Where(r => r.IsEnabled).Select(r => r.Name)),
                ResultText = resultText,
                ElapsedMs = elapsedMs,
                Success = ok,
                ErrorMessage = error,
                CreatedUtc = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            AppPathsLog("Falha ao gravar o historico da analise: " + ex.Message);
        }
    }

    /// <summary>Remove cercas Markdown e mantem somente a partir do primeiro SELECT.</summary>
    private static string CleanSql(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return string.Empty;

        var text = content.Trim();

        var fence = text.IndexOf("```", StringComparison.Ordinal);

        if (fence >= 0)
        {
            var start = text.IndexOf('\n', fence);
            var end = text.LastIndexOf("```", StringComparison.Ordinal);

            if (start > 0 && end > start)
                text = text[(start + 1)..end];
        }

        var select = text.IndexOf("SELECT", StringComparison.OrdinalIgnoreCase);

        if (select < 0)
            return string.Empty;

        return text[select..].Trim().TrimEnd(';').Trim();
    }

    private static string FormatResult(QueryResult result)
    {
        var builder = new StringBuilder();
        builder.Append("Colunas: ");
        builder.AppendLine(string.Join(" | ", result.Columns));
        builder.AppendLine("Linhas: " + result.Rows.Count + (result.Truncated ? " (truncado)" : string.Empty));
        builder.AppendLine();

        foreach (var row in result.Rows)
            builder.AppendLine(string.Join(" | ", row.Select(v => v ?? "NULL")));

        return builder.ToString();
    }

    private static void AppPathsLog(string message) => AskMyBase.Core.AppPaths.Log(message);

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
}
