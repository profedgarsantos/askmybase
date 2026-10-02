using System.Data.Common;
using System.Diagnostics;
using AskMyBase.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using MySqlConnector;
using Npgsql;

namespace AskMyBase.Services.Database;

/// <summary>Consultas de metadados de cada banco relacional.</summary>
public sealed record MetadataQueries(string Tables, string Columns, string PrimaryKeys,
    string ForeignKeys, string? RowCounts);

public abstract class RelationalConnectorBase : IDatabaseConnector
{
    public abstract DatabaseKind Kind { get; }
    public bool SupportsSql => true;

    protected abstract MetadataQueries Metadata { get; }
    protected abstract string BuildConnectionString(ConnectionProfile profile);
    protected abstract string QuoteIdentifier(string identifier);
    protected virtual string TestQuery => "SELECT 1";

    /// <summary>Converte a excecao do driver em uma mensagem exibivel ao usuario.</summary>
    protected virtual string DescribeException(Exception ex, ConnectionProfile profile) => ex.Message;

    /// <summary>Consulta que devolve o nome dos bancos do servidor (1 coluna).</summary>
    protected virtual string DatabasesQuery => string.Empty;

    /// <summary>Consulta alternativa que inclui tambem os bancos de sistema (opcional).</summary>
    protected virtual string SystemDatabasesQuery => string.Empty;

    /// <summary>
    /// Banco usado apenas para listar os bancos do servidor. A listagem precisa
    /// funcionar mesmo quando o campo "Bancos de dados" ainda esta vazio.
    /// </summary>
    protected virtual string DefaultCatalog => string.Empty;

    protected DbConnection CreateConnection(ConnectionProfile profile) => Kind switch
    {
        DatabaseKind.MySql => new MySqlConnection(BuildConnectionString(profile)),
        DatabaseKind.PostgreSql => new NpgsqlConnection(BuildConnectionString(profile)),
        DatabaseKind.SqlServer => new SqlConnection(BuildConnectionString(profile)),
        DatabaseKind.Sqlite => new SqliteConnection(BuildConnectionString(profile)),
        _ => throw new NotSupportedException($"Banco '{Kind}' nao e relacional.")
    };

    public async Task<TestResult> TestAsync(ConnectionProfile profile, CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            await using var connection = CreateConnection(profile);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = TestQuery;
            command.CommandTimeout = 30;
            await command.ExecuteScalarAsync(cancellationToken);

            watch.Stop();
            return TestResult.Success(ValueConvert.MillisecondsSince(watch));
        }
        catch (Exception ex)
        {
            watch.Stop();
            return new TestResult
            {
                Ok = false,
                Message = DescribeException(ex, profile),
                ElapsedMs = ValueConvert.MillisecondsSince(watch)
            };
        }
    }

    public async Task<IReadOnlyList<string>> ListDatabasesAsync(ConnectionProfile profile,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(DatabasesQuery))
            return Array.Empty<string>();

        // A opcao "exibir todos os bancos" troca a consulta pela versao que inclui
        // os bancos de sistema (mysql/information_schema/postgres).
        var query = profile.Extra.GetBool("ShowAllDatabases") && !string.IsNullOrWhiteSpace(SystemDatabasesQuery)
            ? SystemDatabasesQuery
            : DatabasesQuery;

        // Consulta o servidor (e nao o banco em edicao) para que a lista apareca
        // mesmo antes de o usuario informar o primeiro banco.
        var scope = profile.Clone();
        scope.Databases = string.IsNullOrWhiteSpace(DefaultCatalog)
            ? new List<string>()
            : new List<string> { DefaultCatalog };

        var names = new List<string>();

        await using var connection = CreateConnection(scope);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = query;
        command.CommandTimeout = 30;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var name = ValueConvert.ToText(reader.GetValue(0)).Trim();
            if (name.Length > 0)
                names.Add(name);
        }

        names.Sort(StringComparer.OrdinalIgnoreCase);
        return names;
    }

    /// <summary>Bancos atendidos pela conexao (pelo menos um).</summary>
    protected static List<string> ResolveDatabases(ConnectionProfile profile)
    {
        var databases = profile.Databases
            .Where(d => !string.IsNullOrWhiteSpace(d))
            .Select(d => d.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (databases.Count == 0)
            databases.Add(profile.PrimaryDatabase);

        return databases;
    }

    public virtual async Task<DatabaseSchema> ReadSchemaAsync(ConnectionProfile profile,
        CancellationToken cancellationToken = default)
    {
        var databases = ResolveDatabases(profile);
        var schema = new DatabaseSchema { Database = string.Join(", ", databases), Kind = Kind };

        foreach (var database in databases)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var scoped = profile.Clone();
            scoped.Databases = new List<string> { database };

            var partial = await ReadSchemaCoreAsync(scoped, cancellationToken);

            if (databases.Count > 1)
            {
                foreach (var table in partial.Tables)
                {
                    if (!table.SchemaName.Equals(database, StringComparison.OrdinalIgnoreCase))
                        table.SchemaName = $"{database}.{table.SchemaName}";
                }
            }

            schema.Tables.AddRange(partial.Tables);
        }

        schema.Tables = schema.Tables
            .OrderBy(t => t.SchemaName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return schema;
    }

    private async Task<DatabaseSchema> ReadSchemaCoreAsync(ConnectionProfile profile,
        CancellationToken cancellationToken)
    {
        var schema = new DatabaseSchema { Database = profile.PrimaryDatabase, Kind = Kind };
        var tables = new Dictionary<string, SchemaTableInfo>(StringComparer.OrdinalIgnoreCase);

        await using var connection = CreateConnection(profile);
        await connection.OpenAsync(cancellationToken);

        static string Key(string schemaName, string tableName) => $"{schemaName}\u0001{tableName}";

        // 1) Objetos
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = Metadata.Tables;
            command.CommandTimeout = 60;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var schemaName = ValueConvert.ToText(reader.GetValue(0));
                var tableName = ValueConvert.ToText(reader.GetValue(1));
                var objectType = reader.FieldCount > 2 ? ValueConvert.ToText(reader.GetValue(2)) : "BASE TABLE";

                var table = new SchemaTableInfo
                {
                    Name = tableName,
                    SchemaName = schemaName,
                    ObjectType = objectType.Contains("VIEW", StringComparison.OrdinalIgnoreCase) ? "view" : "tabela"
                };

                tables[Key(schemaName, tableName)] = table;
            }
        }

        // 2) Colunas
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = Metadata.Columns;
            command.CommandTimeout = 60;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var schemaName = ValueConvert.ToText(reader.GetValue(0));
                var tableName = ValueConvert.ToText(reader.GetValue(1));
                var key = Key(schemaName, tableName);

                if (!tables.TryGetValue(key, out var table))
                {
                    table = new SchemaTableInfo { Name = tableName, SchemaName = schemaName };
                    tables[key] = table;
                }

                table.Columns.Add(new SchemaColumnInfo
                {
                    Name = ValueConvert.ToText(reader.GetValue(2)),
                    DataType = ValueConvert.ToText(reader.GetValue(3)),
                    IsNullable = ValueConvert.ToBool(reader.GetValue(4)),
                    MaxLength = reader.FieldCount > 5 ? ValueConvert.ToLong(reader.GetValue(5)) : null
                });
            }
        }

        // 3) Chaves primarias
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = Metadata.PrimaryKeys;
            command.CommandTimeout = 60;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var schemaName = ValueConvert.ToText(reader.GetValue(0));
                var tableName = ValueConvert.ToText(reader.GetValue(1));
                var columnName = ValueConvert.ToText(reader.GetValue(2));

                if (!tables.TryGetValue(Key(schemaName, tableName), out var table))
                    continue;

                var column = table.Columns.FirstOrDefault(c =>
                    c.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase));

                if (column is not null)
                    column.IsPrimaryKey = true;
            }
        }

        // 4) Chaves estrangeiras: os relacionamentos entre as tabelas, base das regras.
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = Metadata.ForeignKeys;
            command.CommandTimeout = 60;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                if (reader.FieldCount < 6)
                    break;

                var schemaName = ValueConvert.ToText(reader.GetValue(0));
                var tableName = ValueConvert.ToText(reader.GetValue(1));
                var columnName = ValueConvert.ToText(reader.GetValue(2));
                var referencedSchema = ValueConvert.ToText(reader.GetValue(3));
                var referencedTable = ValueConvert.ToText(reader.GetValue(4));
                var referencedColumn = ValueConvert.ToText(reader.GetValue(5));
                var constraintName = reader.FieldCount > 6 ? ValueConvert.ToText(reader.GetValue(6)) : string.Empty;

                if (!tables.TryGetValue(Key(schemaName, tableName), out var table))
                    continue;

                table.ForeignKeys.Add(new SchemaForeignKeyInfo
                {
                    Name = constraintName,
                    ColumnName = columnName,
                    ReferencedSchema = referencedSchema,
                    ReferencedTable = referencedTable,
                    ReferencedColumn = referencedColumn
                });

                var column = table.Columns.FirstOrDefault(c =>
                    c.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase));

                if (column is not null)
                {
                    column.IsForeignKey = true;
                    column.ReferencedTarget = $"{referencedTable}.{referencedColumn}";
                }
            }
        }

        // 5) Contagem aproximada de linhas (opcional)
        if (!string.IsNullOrWhiteSpace(Metadata.RowCounts))
        {
            try
            {
                await using var command = connection.CreateCommand();
                command.CommandText = Metadata.RowCounts!;
                command.CommandTimeout = 60;

                await using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    var schemaName = ValueConvert.ToText(reader.GetValue(0));
                    var tableName = ValueConvert.ToText(reader.GetValue(1));
                    var rows = reader.FieldCount > 2 ? ValueConvert.ToLong(reader.GetValue(2)) : null;

                    if (rows is >= 0 && tables.TryGetValue(Key(schemaName, tableName), out var table))
                        table.RowCount = rows;
                }
            }
            catch
            {
                // Contagem e apenas informativa.
            }
        }

        schema.Tables = tables.Values
            .OrderBy(t => t.SchemaName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return schema;
    }

    public async Task<QueryResult> RunQueryAsync(ConnectionProfile profile, string query, int maxRows,
        CancellationToken cancellationToken = default)
    {
        var watch = Stopwatch.StartNew();

        try
        {
            await using var connection = CreateConnection(profile);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = query;
            command.CommandTimeout = 120;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var columns = new string[reader.FieldCount];
            for (var i = 0; i < reader.FieldCount; i++)
                columns[i] = reader.GetName(i);

            var rows = new List<string?[]>();
            var truncated = false;

            while (await reader.ReadAsync(cancellationToken))
            {
                if (rows.Count >= maxRows)
                {
                    truncated = true;
                    break;
                }

                var values = new string?[reader.FieldCount];
                for (var i = 0; i < reader.FieldCount; i++)
                    values[i] = reader.IsDBNull(i) ? null : ValueConvert.ToText(reader.GetValue(i));

                rows.Add(values);
            }

            watch.Stop();

            return new QueryResult
            {
                Ok = true,
                Message = $"{(truncated ? $"Primeiras {rows.Count} linhas (limite atingido)" : $"{rows.Count} linha(s)")} em {ValueConvert.MillisecondsSince(watch)} ms",
                Columns = columns,
                Rows = rows,
                ElapsedMs = ValueConvert.MillisecondsSince(watch),
                Truncated = truncated
            };
        }
        catch (Exception ex)
        {
            watch.Stop();
            return new QueryResult
            {
                Ok = false,
                Message = ex.Message,
                ElapsedMs = ValueConvert.MillisecondsSince(watch)
            };
        }
    }

    public string BuildSelectAll(ConnectionProfile profile, SchemaTableInfo table, int rows)
    {
        var qualified = string.IsNullOrWhiteSpace(table.SchemaName)
            ? QuoteIdentifier(table.Name)
            : $"{QuoteIdentifier(table.SchemaName)}.{QuoteIdentifier(table.Name)}";

        // O limite e aplicado na leitura (RunQueryAsync/ReadSampleAsync), nao na sintaxe.
        return $"SELECT * FROM {qualified}";
    }

    public Task<QueryResult> ReadSampleAsync(ConnectionProfile profile, SchemaTableInfo table, int maxRows,
        CancellationToken cancellationToken = default)
        => RunQueryAsync(profile, BuildSelectAll(profile, table, maxRows), maxRows, cancellationToken);
}

public sealed class MySqlConnectorService : RelationalConnectorBase
{
    public override DatabaseKind Kind => DatabaseKind.MySql;

    protected override string QuoteIdentifier(string identifier) => $"`{identifier}`";

    protected override string BuildConnectionString(ConnectionProfile profile)
    {
        if (!string.IsNullOrWhiteSpace(profile.ConnectionString))
            return profile.ConnectionString;

        var builder = new MySqlConnectionStringBuilder
        {
            Server = profile.Host,
            Port = (uint)profile.EffectivePort,
            Database = profile.PrimaryDatabase,
            UserID = profile.Username,
            Password = profile.Password,
            ConnectionTimeout = 20,
            DefaultCommandTimeout = 120,
            AllowUserVariables = true
        };

        var ssl = profile.Extra.Get("SslMode");
        if (!string.IsNullOrWhiteSpace(ssl) && Enum.TryParse<MySqlSslMode>(ssl, true, out var mode))
            builder.SslMode = mode;

        return builder.ConnectionString;
    }

    protected override MetadataQueries Metadata => new(
        Tables: """
            SELECT TABLE_SCHEMA, TABLE_NAME, TABLE_TYPE
            FROM information_schema.TABLES
            WHERE TABLE_SCHEMA = DATABASE()
            ORDER BY TABLE_NAME
            """,
        Columns: """
            SELECT TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME, DATA_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH
            FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE()
            ORDER BY TABLE_NAME, ORDINAL_POSITION
            """,
        PrimaryKeys: """
            SELECT TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME
            FROM information_schema.KEY_COLUMN_USAGE
            WHERE TABLE_SCHEMA = DATABASE() AND CONSTRAINT_NAME = 'PRIMARY'
            """,
        ForeignKeys: """
            SELECT kcu.TABLE_SCHEMA, kcu.TABLE_NAME, kcu.COLUMN_NAME,
                   kcu.REFERENCED_TABLE_SCHEMA, kcu.REFERENCED_TABLE_NAME, kcu.REFERENCED_COLUMN_NAME,
                   kcu.CONSTRAINT_NAME
            FROM information_schema.KEY_COLUMN_USAGE kcu
            WHERE kcu.TABLE_SCHEMA = DATABASE() AND kcu.REFERENCED_TABLE_NAME IS NOT NULL
            ORDER BY kcu.TABLE_NAME, kcu.CONSTRAINT_NAME, kcu.ORDINAL_POSITION
            """,
        RowCounts: """
            SELECT TABLE_SCHEMA, TABLE_NAME, TABLE_ROWS
            FROM information_schema.TABLES
            WHERE TABLE_SCHEMA = DATABASE()
            """);

    protected override string DatabasesQuery => """
        SELECT SCHEMA_NAME
        FROM information_schema.SCHEMATA
        WHERE SCHEMA_NAME NOT IN ('information_schema', 'performance_schema', 'mysql', 'sys')
        ORDER BY SCHEMA_NAME
        """;

    protected override string SystemDatabasesQuery => """
        SELECT SCHEMA_NAME
        FROM information_schema.SCHEMATA
        ORDER BY SCHEMA_NAME
        """;
}

public sealed class PostgreSqlConnectorService : RelationalConnectorBase
{
    public override DatabaseKind Kind => DatabaseKind.PostgreSql;

    protected override string QuoteIdentifier(string identifier) => $"\"{identifier}\"";

    protected override string BuildConnectionString(ConnectionProfile profile)
    {
        if (!string.IsNullOrWhiteSpace(profile.ConnectionString))
            return profile.ConnectionString;

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = profile.Host,
            Port = profile.EffectivePort,
            Database = profile.PrimaryDatabase,
            Username = profile.Username,
            Password = profile.Password,
            Timeout = 20,
            CommandTimeout = 120
        };

        var ssl = profile.Extra.Get("SslMode");
        if (!string.IsNullOrWhiteSpace(ssl) && Enum.TryParse<SslMode>(ssl, true, out var mode))
            builder.SslMode = mode;

        return builder.ConnectionString;
    }

    protected override MetadataQueries Metadata => new(
        Tables: """
            SELECT table_schema, table_name, table_type
            FROM information_schema.tables
            WHERE table_schema NOT IN ('pg_catalog', 'information_schema')
            ORDER BY table_schema, table_name
            """,
        Columns: """
            SELECT table_schema, table_name, column_name, data_type, is_nullable, character_maximum_length
            FROM information_schema.columns
            WHERE table_schema NOT IN ('pg_catalog', 'information_schema')
            ORDER BY table_schema, table_name, ordinal_position
            """,
        PrimaryKeys: """
            SELECT tc.table_schema, tc.table_name, kcu.column_name
            FROM information_schema.table_constraints tc
            JOIN information_schema.key_column_usage kcu
              ON tc.constraint_name = kcu.constraint_name AND tc.table_schema = kcu.table_schema
            WHERE tc.constraint_type = 'PRIMARY KEY'
            """,
        ForeignKeys: """
            SELECT ns.nspname, cl.relname, att.attname,
                   fns.nspname, fcl.relname, fatt.attname,
                   con.conname
            FROM pg_constraint con
            JOIN pg_class cl ON cl.oid = con.conrelid
            JOIN pg_namespace ns ON ns.oid = cl.relnamespace
            JOIN pg_class fcl ON fcl.oid = con.confrelid
            JOIN pg_namespace fns ON fns.oid = fcl.relnamespace
            JOIN LATERAL unnest(con.conkey, con.confkey) AS k(src, dst) ON TRUE
            JOIN pg_attribute att ON att.attrelid = cl.oid AND att.attnum = k.src
            JOIN pg_attribute fatt ON fatt.attrelid = fcl.oid AND fatt.attnum = k.dst
            WHERE con.contype = 'f'
            ORDER BY cl.relname, con.conname
            """,
        RowCounts: """
            SELECT n.nspname, c.relname, c.reltuples::bigint
            FROM pg_class c
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE c.relkind = 'r' AND n.nspname NOT IN ('pg_catalog', 'information_schema')
            """);

    protected override string DatabasesQuery => """
        SELECT datname
        FROM pg_database
        WHERE datistemplate = false AND datallowconn = true
        ORDER BY datname
        """;

    protected override string SystemDatabasesQuery => """
        SELECT datname
        FROM pg_database
        ORDER BY datname
        """;

    protected override string DefaultCatalog => "postgres";
}

public sealed class SqlServerConnectorService : RelationalConnectorBase
{
    public override DatabaseKind Kind => DatabaseKind.SqlServer;

    protected override string QuoteIdentifier(string identifier) => $"[{identifier}]";

    protected override string BuildConnectionString(ConnectionProfile profile)
    {
        if (!string.IsNullOrWhiteSpace(profile.ConnectionString))
            return profile.ConnectionString;

        var extra = profile.Extra;
        var instance = extra.Get("InstanceName");
        var dataSource = string.IsNullOrWhiteSpace(instance)
            ? $"{profile.Host},{profile.EffectivePort}"
            : $"{profile.Host}\\{instance}";

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = dataSource,
            InitialCatalog = profile.PrimaryDatabase,
            ConnectTimeout = 20,
            TrustServerCertificate = extra.GetBool("TrustServerCertificate", true),
            Encrypt = extra.GetBool("Encrypt", false),
            ApplicationName = "AskMyBase"
        };

        if (string.IsNullOrWhiteSpace(profile.Username))
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            builder.UserID = profile.Username;
            builder.Password = profile.Password;
        }

        return builder.ConnectionString;
    }

    protected override MetadataQueries Metadata => new(
        Tables: """
            SELECT TABLE_SCHEMA, TABLE_NAME, TABLE_TYPE
            FROM INFORMATION_SCHEMA.TABLES
            ORDER BY TABLE_SCHEMA, TABLE_NAME
            """,
        Columns: """
            SELECT TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME, DATA_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH
            FROM INFORMATION_SCHEMA.COLUMNS
            ORDER BY TABLE_SCHEMA, TABLE_NAME, ORDINAL_POSITION
            """,
        PrimaryKeys: """
            SELECT tc.TABLE_SCHEMA, tc.TABLE_NAME, kcu.COLUMN_NAME
            FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
            JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu
              ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME
             AND tc.TABLE_SCHEMA = kcu.TABLE_SCHEMA
             AND tc.TABLE_NAME = kcu.TABLE_NAME
            WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
            """,
        ForeignKeys: """
            SELECT s.name, t.name, c.name,
                   rs.name, rt.name, rc.name,
                   fk.name
            FROM sys.foreign_key_columns fkc
            JOIN sys.foreign_keys fk ON fk.object_id = fkc.constraint_object_id
            JOIN sys.tables t ON t.object_id = fkc.parent_object_id
            JOIN sys.schemas s ON s.schema_id = t.schema_id
            JOIN sys.columns c ON c.object_id = fkc.parent_object_id
                              AND c.column_id = fkc.parent_column_id
            JOIN sys.tables rt ON rt.object_id = fkc.referenced_object_id
            JOIN sys.schemas rs ON rs.schema_id = rt.schema_id
            JOIN sys.columns rc ON rc.object_id = fkc.referenced_object_id
                               AND rc.column_id = fkc.referenced_column_id
            ORDER BY s.name, t.name, fk.name
            """,
        RowCounts: """
            SELECT s.name, t.name, SUM(p.rows)
            FROM sys.tables t
            JOIN sys.schemas s ON s.schema_id = t.schema_id
            JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
            GROUP BY s.name, t.name
            """);

    protected override string DatabasesQuery => """
        SELECT name
        FROM sys.databases
        WHERE state = 0 AND database_id > 4
        ORDER BY name
        """;

    protected override string DefaultCatalog => "master";
}

/// <summary>
/// Conector para bancos SQLite (arquivo local). O caminho do arquivo fica no
/// campo "Servidor / IP" ou na connection string; a senha e opcional e atende
/// bases cifradas com SQLCipher. A conexao e aberta somente para leitura.
/// </summary>
public sealed class SqliteConnectorService : RelationalConnectorBase
{
    public override DatabaseKind Kind => DatabaseKind.Sqlite;

    protected override string QuoteIdentifier(string identifier) => $"\"{identifier}\"";

    /// <summary>
    /// O "SELECT 1" nao le o arquivo, entao um arquivo invalido passaria no teste.
    /// Consultar o catalogo forca a leitura da primeira pagina e revela o cabecalho
    /// invalido (arquivo que nao e banco ou senha errada num banco cifrado).
    /// </summary>
    protected override string TestQuery => "SELECT count(*) FROM sqlite_master";

    protected override string BuildConnectionString(ConnectionProfile profile)
    {
        if (!string.IsNullOrWhiteSpace(profile.ConnectionString))
            return profile.ConnectionString;

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = SqlitePath(profile),
            Mode = SqliteOpenMode.ReadOnly
        };

        if (!string.IsNullOrWhiteSpace(profile.Password))
            builder.Password = profile.Password;

        return builder.ConnectionString;
    }

    /// <summary>Caminho do arquivo, informado no campo Host ou na connection string.</summary>
    private static string SqlitePath(ConnectionProfile profile)
    {
        if (!string.IsNullOrWhiteSpace(profile.Host))
            return profile.Host.Trim();

        if (!string.IsNullOrWhiteSpace(profile.ConnectionString))
        {
            try
            {
                return new SqliteConnectionStringBuilder(profile.ConnectionString).DataSource;
            }
            catch
            {
                // Connection string invalida: cai no caminho vazio.
            }
        }

        return string.Empty;
    }

    /// <summary>O nome exibido do banco e o do proprio arquivo.</summary>
    public override async Task<DatabaseSchema> ReadSchemaAsync(ConnectionProfile profile,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var schema = await base.ReadSchemaAsync(profile, cancellationToken);
            var path = SqlitePath(profile);

            if (!string.IsNullOrWhiteSpace(path))
                schema.Database = Path.GetFileName(path);

            return schema;
        }
        catch (Exception ex)
        {
            // Traduz o erro do driver para uma mensagem clara (ex.: senha errada).
            throw new InvalidOperationException(DescribeException(ex, profile), ex);
        }
    }

    /// <summary>
    /// Traduz os erros mais comuns do SQLite. O codigo 26 (NOTADB) e ambiguo:
    /// aparece tanto para um arquivo que nao e banco quanto para senha errada
    /// num arquivo cifrado (SQLCipher). A mensagem orienta o usuario nos dois casos.
    /// </summary>
    protected override string DescribeException(Exception ex, ConnectionProfile profile)
    {
        if (ex is not SqliteException sqlite)
            return ex.Message;

        return sqlite.SqliteErrorCode switch
        {
            26 when !string.IsNullOrWhiteSpace(profile.Password) =>
                "Senha incorreta: o banco parece cifrado (SQLCipher) e a senha informada nao abriu o arquivo.",
            26 =>
                "O arquivo nao e um banco SQLite valido ou esta cifrado (SQLCipher). "
                + "Se ele for cifrado, informe a senha.",
            14 => "Arquivo do banco nao encontrado ou sem permissao de leitura. Confira o caminho informado.",
            11 => "O arquivo parece corrompido ou nao esta no formato SQLite.",
            _ => ex.Message
        };
    }

    protected override MetadataQueries Metadata => new(
        Tables: """
            SELECT 'main' AS schema_name, name AS table_name, type AS object_type
            FROM sqlite_master
            WHERE type IN ('table', 'view') AND name NOT LIKE 'sqlite_%'
            ORDER BY name
            """,
        Columns: """
            SELECT 'main' AS schema_name, m.name AS table_name, p.name AS column_name,
                   p.type AS data_type,
                   CASE WHEN p.[notnull] = 0 THEN 'YES' ELSE 'NO' END AS is_nullable
            FROM sqlite_master m
            JOIN pragma_table_info(m.name) p
            WHERE m.type IN ('table', 'view') AND m.name NOT LIKE 'sqlite_%'
            ORDER BY m.name, p.cid
            """,
        PrimaryKeys: """
            SELECT 'main' AS schema_name, m.name AS table_name, p.name AS column_name
            FROM sqlite_master m
            JOIN pragma_table_info(m.name) p
            WHERE m.type = 'table' AND m.name NOT LIKE 'sqlite_%' AND p.pk > 0
            ORDER BY m.name, p.pk
            """,
        ForeignKeys: """
            SELECT 'main' AS schema_name, m.name AS table_name, fk.[from] AS column_name,
                   'main' AS ref_schema, fk.[table] AS ref_table, fk.[to] AS ref_column,
                   ('fk_' || m.name || '_' || fk.[id]) AS constraint_name
            FROM sqlite_master m
            JOIN pragma_foreign_key_list(m.name) fk
            WHERE m.type = 'table' AND m.name NOT LIKE 'sqlite_%'
            ORDER BY m.name, fk.[id]
            """,
        RowCounts: null);
}
