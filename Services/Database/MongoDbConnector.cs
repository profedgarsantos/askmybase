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

    private static IMongoDatabase CreateDatabase(ConnectionProfile profile)
    {
        var settings = MongoClientSettings.FromConnectionString(BuildConnectionString(profile));
        settings.ConnectTimeout = TimeSpan.FromSeconds(20);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(20);

        return new MongoClient(settings).GetDatabase(profile.PrimaryDatabase);
    }

    public async Task<TestResult> TestAsync(ConnectionProfile profile, CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            var database = CreateDatabase(profile);
            using var cursor = await database.ListCollectionNamesAsync(cancellationToken: cancellationToken);
            var names = await cursor.ToListAsync(cancellationToken);

            watch.Stop();
            return TestResult.Success(ValueConvert.MillisecondsSince(watch),
                $"Conexao estabelecida. {names.Count} colecao(oes) visiveis.");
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
        var database = CreateDatabase(profile);
        var schema = new DatabaseSchema { Database = profile.PrimaryDatabase, Kind = Kind };

        using var cursor = await database.ListCollectionNamesAsync(cancellationToken: cancellationToken);
        var names = await cursor.ToListAsync(cancellationToken);

        foreach (var name in names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
        {
            var table = new SchemaTableInfo { Name = name, SchemaName = profile.PrimaryDatabase, ObjectType = "colecao" };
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
            var database = CreateDatabase(profile);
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
