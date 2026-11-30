using AskMyBase.Core;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AskMyBase.Data;

/// <summary>
/// Banco local da aplicacao: SQLite criptografado com SQLCipher, acessado via EF Core.
/// A chave vem da senha mestra (MasterKeyStore), portanto nada fica em texto plano em disco.
/// Cada operacao usa um contexto curto (sem estado compartilhado entre telas).
/// </summary>
public sealed class AppDatabase
{
    private readonly string _connectionString;

    public AppDatabase(string databaseKey)
    {
        AppPaths.EnsureCreated();

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = AppPaths.DatabaseFile,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Password = databaseKey,
            Pooling = false
        }.ToString();
    }

    /// <summary>Cria um contexto EF Core com a conexao SQLCipher configurada.</summary>
    public AppDbContext CreateContext()
    {
        var connection = new SqliteConnection(_connectionString);
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        return new AppDbContext(options);
    }

    /// <summary>Cria o schema quando necessario e valida a senha do banco.</summary>
    public void Initialize()
    {
        using (var context = CreateContext())
        {
            // Valida a chave: com SQLCipher o arquivo aparece como corrompido se a senha estiver errada.
            context.Database.EnsureCreated();
            context.Settings.Count();

            UpgradeQuestionsTable(context);
            UpgradeConnectionsTable(context);
            UpgradeAiProvidersTable(context);
            UpgradeModelCatalogTable(context);
            DropObsoleteIndexes(context);
        }

        AppPaths.Log("Banco local inicializado em " + AppPaths.DatabaseFile);
    }

    /// <summary>
    /// Como o cofre usa EnsureCreated (sem migrations do EF), cofres antigos nao
    /// ganham colunas novas automaticamente. Aqui adicionamos as colunas que
    /// faltam na tabela Questions para que a lista de perguntas/respostas funcione.
    /// </summary>
    private static void UpgradeQuestionsTable(AppDbContext context) => AddMissingColumns(context, "Questions",
        new (string Name, string Ddl)[]
        {
            ("Description", "ALTER TABLE Questions ADD COLUMN Description TEXT NOT NULL DEFAULT ''"),
            ("SqlGenerated", "ALTER TABLE Questions ADD COLUMN SqlGenerated TEXT NOT NULL DEFAULT ''"),
            ("Answer", "ALTER TABLE Questions ADD COLUMN Answer TEXT NOT NULL DEFAULT ''"),
            ("ProviderName", "ALTER TABLE Questions ADD COLUMN ProviderName TEXT NOT NULL DEFAULT ''"),
            ("Model", "ALTER TABLE Questions ADD COLUMN Model TEXT NOT NULL DEFAULT ''"),
            ("LastRunUtc", "ALTER TABLE Questions ADD COLUMN LastRunUtc TEXT NULL")
        });

    /// <summary>Colunas do resumo da estrutura gerado pela IA e guardadas em cada conexao.</summary>
    private static void UpgradeConnectionsTable(AppDbContext context) => AddMissingColumns(context, "Connections",
        new (string Name, string Ddl)[]
        {
            ("SchemaSummary", "ALTER TABLE Connections ADD COLUMN SchemaSummary TEXT NOT NULL DEFAULT ''"),
            ("SchemaSummaryUtc", "ALTER TABLE Connections ADD COLUMN SchemaSummaryUtc TEXT NULL")
        });

    /// <summary>Colunas com o resultado do teste de chamada de cada provedor de IA.</summary>
    private static void UpgradeAiProvidersTable(AppDbContext context) => AddMissingColumns(context, "AiProviders",
        new (string Name, string Ddl)[]
        {
            ("LastTestUtc", "ALTER TABLE AiProviders ADD COLUMN LastTestUtc TEXT NULL"),
            ("LastTestOk", "ALTER TABLE AiProviders ADD COLUMN LastTestOk INTEGER NULL"),
            ("LastTestMessage", "ALTER TABLE AiProviders ADD COLUMN LastTestMessage TEXT NOT NULL DEFAULT ''")
        });

    /// <summary>
    /// Capacidade de "temperature" por modelo. Fica nula nos cofres antigos ate a
    /// proxima atualizacao do catalogo (models.dev) ou ate uma chamada real recusar
    /// o parametro.
    /// </summary>
    private static void UpgradeModelCatalogTable(AppDbContext context) => AddMissingColumns(context, "ModelCatalog",
        new (string Name, string Ddl)[]
        {
            ("SupportsTemperature", "ALTER TABLE ModelCatalog ADD COLUMN SupportsTemperature INTEGER NULL")
        });

    /// <summary>
    /// O indice unico em Kind existia quando so havia os tres provedores embutidos.
    /// Com os provedores personalizados varios registros passam a ter o mesmo Kind,
    /// por isso o indice e removido de cofres que ainda o possuem.
    /// </summary>
    private static void DropObsoleteIndexes(AppDbContext context)
        => context.Database.ExecuteSqlRaw("DROP INDEX IF EXISTS IX_AiProviders_Kind;");

    /// <summary>Adiciona as colunas que ainda nao existem na tabela informada.</summary>
    private static void AddMissingColumns(AppDbContext context, string table, (string Name, string Ddl)[] columns)
    {
        var connection = context.Database.GetDbConnection();
        var opened = connection.State != ConnectionState.Open;
        if (opened)
            connection.Open();

        try
        {
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var command = connection.CreateCommand())
            {
                command.CommandText = $"PRAGMA table_info({table});";

                using var reader = command.ExecuteReader();
                while (reader.Read())
                    existing.Add(reader.GetString(1));
            }

            foreach (var (name, ddl) in columns)
            {
                if (existing.Contains(name))
                    continue;

                using var command = connection.CreateCommand();
                command.CommandText = ddl;
                command.ExecuteNonQuery();
            }
        }
        finally
        {
            if (opened)
                connection.Close();
        }
    }

    public string? GetSetting(string key)
    {
        using var context = CreateContext();
        return context.Settings.FirstOrDefault(s => s.Key == key)?.Value;
    }

    public void SetSetting(string key, string value)
    {
        using var context = CreateContext();

        var setting = context.Settings.FirstOrDefault(s => s.Key == key);

        if (setting is null)
            context.Settings.Add(new AppSetting { Key = key, Value = value });
        else
            setting.Value = value;

        context.SaveChanges();
    }
}
