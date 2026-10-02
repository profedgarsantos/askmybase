using AskMyBase.Models;

namespace AskMyBase.Services.Database;

public interface IDatabaseConnector
{
    DatabaseKind Kind { get; }
    bool SupportsSql { get; }

    Task<TestResult> TestAsync(ConnectionProfile profile, CancellationToken cancellationToken = default);

    /// <summary>Bancos de dados disponiveis no servidor, para o select da tela de conexao.</summary>
    Task<IReadOnlyList<string>> ListDatabasesAsync(ConnectionProfile profile,
        CancellationToken cancellationToken = default);

    Task<DatabaseSchema> ReadSchemaAsync(ConnectionProfile profile, CancellationToken cancellationToken = default);

    Task<QueryResult> RunQueryAsync(ConnectionProfile profile, string query, int maxRows,
        CancellationToken cancellationToken = default);

    /// <summary>Le uma amostra de linhas/documentos de um objeto, para dar contexto a IA.</summary>
    Task<QueryResult> ReadSampleAsync(ConnectionProfile profile, SchemaTableInfo table, int maxRows,
        CancellationToken cancellationToken = default);
}

public sealed class DatabaseConnectorFactory
{
    private readonly Dictionary<DatabaseKind, IDatabaseConnector> _connectors = new();

    public DatabaseConnectorFactory(IEnumerable<IDatabaseConnector> connectors)
    {
        foreach (var connector in connectors)
            _connectors[connector.Kind] = connector;
    }

    public static DatabaseConnectorFactory CreateDefault() => new(new IDatabaseConnector[]
    {
        new MySqlConnectorService(),
        new PostgreSqlConnectorService(),
        new SqlServerConnectorService(),
        new SqliteConnectorService(),
        new MongoDbConnectorService(),
        new FirebaseConnectorService()
    });

    public IDatabaseConnector For(DatabaseKind kind)
        => _connectors.TryGetValue(kind, out var connector)
            ? connector
            : throw new NotSupportedException($"Banco '{kind}' nao suportado.");

    public IDatabaseConnector For(ConnectionProfile profile) => For(profile.Kind);
}
