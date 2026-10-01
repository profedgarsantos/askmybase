using System.Diagnostics;
using AskMyBase.Models;
using Google.Cloud.Firestore;

namespace AskMyBase.Services.Database;

/// <summary>Firebase (Cloud Firestore): estrutura inferida das colecoes raiz.</summary>
public sealed class FirebaseConnectorService : IDatabaseConnector
{
    private const int SchemaSampleSize = 5;

    public DatabaseKind Kind => DatabaseKind.Firebase;
    public bool SupportsSql => false;

    private static FirestoreDb CreateDatabase(ConnectionProfile profile)
    {
        var bag = profile.Extra;
        var projectId = bag.Get("ProjectId") ?? profile.PrimaryDatabase;

        if (string.IsNullOrWhiteSpace(projectId))
            throw new InvalidOperationException("Informe o ProjectId do Firebase (campo Extra: ProjectId).");

        var builder = new FirestoreDbBuilder { ProjectId = projectId };

        var credentialsPath = bag.Get("CredentialsPath");
        if (!string.IsNullOrWhiteSpace(credentialsPath))
        {
            if (!File.Exists(credentialsPath))
                throw new FileNotFoundException(
                    "Arquivo de credenciais (service account) do Firebase nao encontrado.", credentialsPath);

            builder.CredentialsPath = credentialsPath;
        }

        var databaseId = bag.Get("DatabaseId");
        if (!string.IsNullOrWhiteSpace(databaseId))
            builder.DatabaseId = databaseId;

        return builder.Build();
    }

    public async Task<TestResult> TestAsync(ConnectionProfile profile, CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            var database = CreateDatabase(profile);
            var found = 0;

            await foreach (var collection in database.ListRootCollectionsAsync().WithCancellation(cancellationToken))
            {
                found++;
                if (found >= 5)
                    break;
            }

            watch.Stop();
            return TestResult.Success(ValueConvert.MillisecondsSince(watch),
                found == 0
                    ? "Conexao estabelecida, mas nenhuma colecao raiz foi encontrada."
                    : $"Conexao estabelecida. {found} coleca(oes) raiz visiveis.");
        }
        catch (Exception ex)
        {
            watch.Stop();
            return TestResult.Failure(ex, ValueConvert.MillisecondsSince(watch));
        }
    }

    /// <summary>O Firestore nao expoe a lista de bancos pela API usada aqui.</summary>
    public Task<IReadOnlyList<string>> ListDatabasesAsync(ConnectionProfile profile,
        CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());

    public async Task<DatabaseSchema> ReadSchemaAsync(ConnectionProfile profile,
        CancellationToken cancellationToken = default)
    {
        var database = CreateDatabase(profile);
        var schema = new DatabaseSchema { Database = profile.PrimaryDatabase, Kind = Kind };

        await foreach (var collection in database.ListRootCollectionsAsync().WithCancellation(cancellationToken))
        {
            var table = new SchemaTableInfo
            {
                Name = collection.Id,
                SchemaName = "firestore",
                ObjectType = "colecao"
            };

            var fields = new Dictionary<string, SchemaColumnInfo>(StringComparer.OrdinalIgnoreCase);

            try
            {
                var snapshot = await collection.Limit(SchemaSampleSize).GetSnapshotAsync(cancellationToken);

                foreach (var document in snapshot.Documents)
                {
                    foreach (var pair in document.ToDictionary())
                    {
                        if (fields.TryGetValue(pair.Key, out var existing))
                        {
                            existing.IsNullable = true;
                            continue;
                        }

                        fields[pair.Key] = new SchemaColumnInfo
                        {
                            Name = pair.Key,
                            DataType = DescribeType(pair.Value),
                            IsNullable = pair.Value is null
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                fields["_erro"] = new SchemaColumnInfo { Name = "_erro", DataType = "n/d - " + ex.Message };
            }

            var idField = fields.TryGetValue("Id", out var id) ? id : null;
            if (idField is not null)
            {
                idField.IsPrimaryKey = true;
                idField.IsNullable = false;
            }

            table.Columns = fields.Values
                .OrderByDescending(c => c.IsPrimaryKey)
                .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            schema.Tables.Add(table);
        }

        return schema;
    }

    public Task<QueryResult> RunQueryAsync(ConnectionProfile profile, string query, int maxRows,
        CancellationToken cancellationToken = default)
        => Task.FromResult(new QueryResult
        {
            Ok = false,
            Message = "Firestore nao usa SQL. Use a aba Análise com a coleta de amostras."
        });

    public async Task<QueryResult> ReadSampleAsync(ConnectionProfile profile, SchemaTableInfo table, int maxRows,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var database = CreateDatabase(profile);
            var collection = database.Collection(table.Name);
            var snapshot = await collection.Limit(Math.Max(1, maxRows)).GetSnapshotAsync(cancellationToken);

            var columns = new List<string>();
            var rows = new List<string?[]>();

            foreach (var document in snapshot.Documents)
            {
                var values = document.ToDictionary();

                foreach (var key in values.Keys)
                {
                    if (!columns.Contains(key, StringComparer.OrdinalIgnoreCase))
                        columns.Add(key);
                }

                var row = new string?[columns.Count];
                for (var i = 0; i < columns.Count; i++)
                {
                    row[i] = values.TryGetValue(columns[i], out var value) ? DescribeValue(value) : null;
                }

                rows.Add(row);
            }

            return new QueryResult
            {
                Ok = true,
                Message = $"{rows.Count} documento(s)",
                Columns = columns.ToArray(),
                Rows = rows
            };
        }
        catch (Exception ex)
        {
            return new QueryResult { Ok = false, Message = ex.Message };
        }
    }

    private static string DescribeType(object? value) => value switch
    {
        null => "null",
        string => "string",
        bool => "boolean",
        byte or short or int or long => "inteiro",
        float or double or decimal => "decimal",
        Timestamp or DateTime or DateTimeOffset => "timestamp",
        DocumentReference => "referencia",
        GeoPoint => "geoponto",
        Blob => "binario",
        IDictionary<string, object> => "mapa",
        IEnumerable<object> => "array",
        _ => value.GetType().Name.ToLowerInvariant()
    };

    private static string DescribeValue(object? value) => value switch
    {
        null => "null",
        Timestamp timestamp => timestamp.ToDateTime().ToString("yyyy-MM-dd HH:mm:ss"),
        DateTime date => date.ToString("yyyy-MM-dd HH:mm:ss"),
        DocumentReference reference => reference.Path,
        IDictionary<string, object> map => string.Join(", ", map.Take(5).Select(p => $"{p.Key}={DescribeValue(p.Value)}")),
        IEnumerable<object> list => string.Join(", ", list.Take(5).Select(DescribeValue)),
        var other => Truncate(other.ToString() ?? string.Empty)
    };

    private static string Truncate(string value) => value.Length > 180 ? value[..180] + "..." : value;
}
