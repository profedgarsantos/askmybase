using System.Diagnostics;
using AskMyBase.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AskMyBase.Services.Database;

/// <summary>MongoDB: estrutura inferida por amostragem de documentos.</summary>
public sealed class MongoDbConnectorService : IDatabaseConnector
{
    private const int SchemaSampleSize = 10;

    public DatabaseKind Kind => DatabaseKind.MongoDb;
    public bool SupportsSql => false;

    private static string BuildConnectionString(ConnectionProfile profile)
    {
        if (!string.IsNullOrWhiteSpace(profile.ConnectionString))
            return profile.ConnectionString;

        var bag = profile.Extra;
        var useSrv = bag.GetBool("UseSrv");
        var scheme = useSrv ? "mongodb+srv" : "mongodb";
        var host = useSrv ? profile.Host : $"{profile.Host}:{profile.EffectivePort}";

        var credentials = string.IsNullOrWhiteSpace(profile.Username)
            ? string.Empty
            : $"{Uri.EscapeDataString(profile.Username)}:{Uri.EscapeDataString(profile.Password)}@";

        var authSource = bag.Get("AuthSource");
        var query = string.IsNullOrWhiteSpace(authSource) ? string.Empty : $"/?authSource={authSource}";

        return $"{scheme}://{credentials}{host}{query}";
    }

    /// <summary>Bancos internos do MongoDB que nao interessam a leitura da estrutura.</summary>
    private static readonly string[] SystemDatabases = { "admin", "local", "config" };

    private static IMongoClient CreateClient(ConnectionProfile profile)
    {
        var settings = MongoClientSettings.FromConnectionString(BuildConnectionString(profile));
        settings.ConnectTimeout = TimeSpan.FromSeconds(20);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(20);

        return new MongoClient(settings);
    }

    private static IMongoDatabase CreateDatabase(ConnectionProfile profile)
        => CreateClient(profile).GetDatabase(profile.PrimaryDatabase);

    /// <summary>
    /// Bancos que serao lidos: os informados na conexao ou, quando nenhum foi
    /// informado, todos os bancos do servidor (sem os internos). Assim a leitura
    /// funciona mesmo que o campo "Banco de dados" fique em branco.
    /// </summary>
    private static async Task<List<string>> ResolveDatabasesAsync(IMongoClient client, ConnectionProfile profile,
        CancellationToken cancellationToken)
    {
        var requested = profile.Databases
            .Where(d => !string.IsNullOrWhiteSpace(d))
            .Select(d => d.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (requested.Count > 0)
            return requested;

        using var cursor = await client.ListDatabaseNamesAsync(cancellationToken);
        var all = await cursor.ToListAsync(cancellationToken);

        return all
            .Where(name => !SystemDatabases.Contains(name, StringComparer.OrdinalIgnoreCase))
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<TestResult> TestAsync(ConnectionProfile profile, CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            var client = CreateClient(profile);

            if (string.IsNullOrWhiteSpace(profile.PrimaryDatabase))
            {
                // Sem banco informado: valida o servidor pela lista de bancos.
                var databases = await ResolveDatabasesAsync(client, profile, cancellationToken);
                if (databases.Count == 0)
                    throw new InvalidOperationException("Nenhum banco de dados visivel neste servidor MongoDB.");

                watch.Stop();
                return TestResult.Success(ValueConvert.MillisecondsSince(watch),
                    $"Conexao estabelecida. {databases.Count} banco(s) visiveis.");
            }

            using (var cursor = await client.GetDatabase(profile.PrimaryDatabase)
                .ListCollectionNamesAsync(cancellationToken: cancellationToken))
            {
                var names = await cursor.ToListAsync(cancellationToken);

                watch.Stop();
                return TestResult.Success(ValueConvert.MillisecondsSince(watch),
                    $"Conexao estabelecida. {names.Count} colecao(oes) visiveis.");
            }
        }
        catch (Exception ex)
        {
            watch.Stop();
            return TestResult.Failure(ex, ValueConvert.MillisecondsSince(watch));
        }
    }

    public async Task<IReadOnlyList<string>> ListDatabasesAsync(ConnectionProfile profile,
        CancellationToken cancellationToken = default)
    {
        var settings = MongoClientSettings.FromConnectionString(BuildConnectionString(profile));
        settings.ConnectTimeout = TimeSpan.FromSeconds(20);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(20);

        using var cursor = await new MongoClient(settings).ListDatabaseNamesAsync(cancellationToken);
        var names = await cursor.ToListAsync(cancellationToken);

        return names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public async Task<DatabaseSchema> ReadSchemaAsync(ConnectionProfile profile,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient(profile);
        var databases = await ResolveDatabasesAsync(client, profile, cancellationToken);

        var schema = new DatabaseSchema
        {
            Database = databases.Count == 0 ? profile.PrimaryDatabase : string.Join(", ", databases),
            Kind = Kind
        };

        foreach (var databaseName in databases)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var database = client.GetDatabase(databaseName);

            using var cursor = await database.ListCollectionNamesAsync(cancellationToken: cancellationToken);
            var names = await cursor.ToListAsync(cancellationToken);

            foreach (var name in names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
            {
                var table = new SchemaTableInfo { Name = name, SchemaName = databaseName, ObjectType = "colecao" };
                var fields = new Dictionary<string, SchemaColumnInfo>(StringComparer.OrdinalIgnoreCase);

                try
                {
                    var documents = await database.GetCollection<BsonDocument>(name)
                        .Find(FilterDefinition<BsonDocument>.Empty)
                        .Limit(SchemaSampleSize)
                        .ToListAsync(cancellationToken);

                    foreach (var document in documents)
                    {
                        foreach (var element in document.Elements)
                        {
                            if (fields.TryGetValue(element.Name, out var existing))
                            {
                                existing.IsNullable = true;
                                continue;
                            }

                            fields[element.Name] = new SchemaColumnInfo
                            {
                                Name = element.Name,
                                DataType = DescribeBsonType(element.Value),
                                IsNullable = !element.Name.Equals("_id", StringComparison.OrdinalIgnoreCase)
                            };
                        }
                    }

                    if (fields.TryGetValue("_id", out var id))
                    {
                        id.IsPrimaryKey = true;
                        id.IsNullable = false;
                    }

                    table.RowCount = await database.GetCollection<BsonDocument>(name)
                        .EstimatedDocumentCountAsync(cancellationToken: cancellationToken);
                }
                catch (Exception ex)
                {
                    fields["_erro"] = new SchemaColumnInfo { Name = "_erro", DataType = "n/d - " + ex.Message };
                }

                table.Columns = fields.Values
                    .OrderByDescending(c => c.IsPrimaryKey)
                    .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                schema.Tables.Add(table);
            }
        }

        return schema;
    }

    public async Task<QueryResult> RunQueryAsync(ConnectionProfile profile, string query, int maxRows,
        CancellationToken cancellationToken = default)
    {
        // Sem SQL: o texto informado e interpretado como colecao e um filtro JSON.
        var parts = query.Split('|', 2, StringSplitOptions.TrimEntries);
        var collectionName = parts[0];

        var filter = FilterDefinition<BsonDocument>.Empty;
        if (parts.Length == 2 && !string.IsNullOrWhiteSpace(parts[1]))
        {
            if (!BsonDocument.TryParse(parts[1], out var parsed))
                return new QueryResult { Ok = false, Message = "Filtro JSON invalido. Use: colecao | { \"campo\": \"valor\" }" };

            filter = new BsonDocumentFilterDefinition<BsonDocument>(parsed);
        }

        try
        {
            var database = CreateDatabase(profile);
            var documents = await database.GetCollection<BsonDocument>(collectionName)
                .Find(filter)
                .Limit(maxRows + 1)
                .ToListAsync(cancellationToken);

            return BuildResult(documents, maxRows);
        }
        catch (Exception ex)
        {
            return new QueryResult { Ok = false, Message = ex.Message };
        }
    }

    public async Task<QueryResult> ReadSampleAsync(ConnectionProfile profile, SchemaTableInfo table, int maxRows,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // A colecao pode vir de qualquer banco listado na conexao: o nome do
            // banco fica no SchemaName da tabela lida em ReadSchemaAsync.
            var databaseName = string.IsNullOrWhiteSpace(table.SchemaName)
                ? profile.PrimaryDatabase
                : table.SchemaName;

            var database = CreateClient(profile).GetDatabase(databaseName);
            var documents = await database.GetCollection<BsonDocument>(table.Name)
                .Find(FilterDefinition<BsonDocument>.Empty)
                .Limit(Math.Max(1, maxRows) + 1)
                .ToListAsync(cancellationToken);

            return BuildResult(documents, maxRows);
        }
        catch (Exception ex)
        {
            return new QueryResult { Ok = false, Message = ex.Message };
        }
    }

    private static QueryResult BuildResult(List<BsonDocument> documents, int maxRows)
    {
        var truncated = documents.Count > maxRows;
        var taken = documents.Take(maxRows).ToList();

        var columns = new List<string>();
        foreach (var document in taken)
        {
            foreach (var element in document.Elements)
            {
                if (!columns.Contains(element.Name, StringComparer.OrdinalIgnoreCase))
                    columns.Add(element.Name);
            }
        }

        var rows = new List<string?[]>();
        foreach (var document in taken)
        {
            var values = new string?[columns.Count];
            for (var i = 0; i < columns.Count; i++)
            {
                values[i] = document.TryGetValue(columns[i], out var value) && !value.IsBsonNull
                    ? DescribeBsonValue(value)
                    : null;
            }

            rows.Add(values);
        }

        return new QueryResult
        {
            Ok = true,
            Message = truncated ? $"Primeiros {taken.Count} documentos (limite atingido)" : $"{taken.Count} documento(s)",
            Columns = columns.ToArray(),
            Rows = rows,
            Truncated = truncated
        };
    }

    private static string DescribeBsonType(BsonValue value) => value.BsonType switch
    {
        BsonType.ObjectId => "objectid",
        BsonType.String => "string",
        BsonType.Int32 => "int32",
        BsonType.Int64 => "int64",
        BsonType.Double => "double",
        BsonType.Decimal128 => "decimal",
        BsonType.Boolean => "boolean",
        BsonType.DateTime => "datetime",
        BsonType.Array => "array",
        BsonType.Document => "documento",
        BsonType.Null => "null",
        BsonType.Binary => "binario",
        BsonType.Timestamp => "timestamp",
        _ => value.BsonType.ToString().ToLowerInvariant()
    };

    private static string DescribeBsonValue(BsonValue value)
    {
        var raw = value.BsonType switch
        {
            BsonType.DateTime when value.ToUniversalTime() is var date => date.ToString("yyyy-MM-dd HH:mm:ss"),
            BsonType.ObjectId => value.AsObjectId.ToString(),
            _ => value.ToString() ?? string.Empty
        };

        return raw.Length > 180 ? raw[..180] + "..." : raw;
    }
}
