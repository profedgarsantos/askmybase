using AskMyBase.Core;

namespace AskMyBase.Models;

public enum DatabaseKind
{
    MySql,
    PostgreSql,
    SqlServer,
    MongoDb,
    Firebase,
    Sqlite
}

public enum AiProviderKind
{
    /// <summary>Claude / Claude Code (Anthropic).</summary>
    ClaudeCode,

    /// <summary>ChatGPT (OpenAI).</summary>
    ChatGpt,

    /// <summary>DeepSeek (API compativel com OpenAI).</summary>
    DeepSeek,

    /// <summary>Provedor cadastrado pelo usuario (API compativel com OpenAI).</summary>
    Custom
}

public enum AiInvocationMode
{
    /// <summary>Chamada HTTP na API do provedor.</summary>
    Api,

    /// <summary>Executa o binario do Claude Code instalado na maquina.</summary>
    Cli
}

public enum RuleType
{
    /// <summary>Regra tecnica derivada da estrutura do banco.</summary>
    Configured,

    /// <summary>Regra escrita pelo usuario.</summary>
    UserDefined
}

public enum RuleSource
{
    Manual,
    Schema,
    SourceCode
}

public enum ModelSource
{
    Static,
    Live
}

public static class DatabaseKindInfo
{
    public static int DefaultPort(DatabaseKind kind) => kind switch
    {
        DatabaseKind.MySql => 3306,
        DatabaseKind.PostgreSql => 5432,
        DatabaseKind.SqlServer => 1433,
        DatabaseKind.MongoDb => 27017,
        _ => 0
    };

    /// <summary>Servidor sugerido para o tipo (vazio quando o tipo nao usa servidor).</summary>
    public static string DefaultHost(DatabaseKind kind) => kind switch
    {
        DatabaseKind.MySql => "localhost",
        DatabaseKind.PostgreSql => "localhost",
        DatabaseKind.SqlServer => "localhost",
        DatabaseKind.MongoDb => "localhost",
        _ => string.Empty
    };

    /// <summary>Usuario sugerido para o tipo (vazio quando o tipo nao usa usuario).</summary>
    public static string DefaultUsername(DatabaseKind kind) => kind switch
    {
        DatabaseKind.MySql => "root",
        DatabaseKind.PostgreSql => "postgres",
        _ => string.Empty
    };

    /// <summary>Banco inicial sugerido (vazio quando o servidor nao exige um banco).</summary>
    public static string DefaultDatabase(DatabaseKind kind) => kind switch
    {
        DatabaseKind.PostgreSql => "postgres",
        DatabaseKind.SqlServer => "master",
        _ => string.Empty
    };

    /// <summary>Tipos em que a listagem pode incluir os bancos de sistema (opcional).</summary>
    public static bool HasSystemDatabases(DatabaseKind kind) => kind is DatabaseKind.MySql
        or DatabaseKind.PostgreSql;

    /// <summary>Bancos relacionais: usam SQL, tabelas, colunas e chaves estrangeiras.</summary>
    public static bool IsSql(DatabaseKind kind) => kind is DatabaseKind.MySql
        or DatabaseKind.PostgreSql or DatabaseKind.SqlServer or DatabaseKind.Sqlite;

    /// <summary>Bancos relacionais (alias semantico de <see cref="IsSql"/>).</summary>
    public static bool IsRelational(DatabaseKind kind) => IsSql(kind);

    /// <summary>Bancos NoSQL orientados a documentos (MongoDB e Firestore): colecoes e campos.</summary>
    public static bool IsNoSql(DatabaseKind kind) => kind is DatabaseKind.MongoDb
        or DatabaseKind.Firebase;

    /// <summary>Rotulo do objeto de dados no vocabulario do tipo: "tabela" ou "colecao".</summary>
    public static string ObjectLabel(DatabaseKind kind) => IsNoSql(kind) ? "colecao" : "tabela";

    /// <summary>Rotulo do registro no vocabulario do tipo: "linha" ou "documento".</summary>
    public static string RowLabel(DatabaseKind kind) => IsNoSql(kind) ? "documento" : "linha";

    public static string Display(DatabaseKind kind) => kind switch
    {
        DatabaseKind.MySql => "MySQL",
        DatabaseKind.PostgreSql => "PostgreSQL",
        DatabaseKind.SqlServer => "SQL Server",
        DatabaseKind.MongoDb => "MongoDB",
        DatabaseKind.Firebase => "Firebase / Firestore",
        DatabaseKind.Sqlite => "SQLite",
        _ => kind.ToString()
    };

    /// <summary>Rede exibida no seletor de tipo de conexao (estilo HeidiSQL).</summary>
    public static string NetworkDisplay(DatabaseKind kind) => kind switch
    {
        DatabaseKind.MySql => "MariaDB ou MySQL (TCP/IP)",
        DatabaseKind.PostgreSql => "PostgreSQL (TCP/IP)",
        DatabaseKind.SqlServer => "Microsoft SQL Server (TCP/IP)",
        DatabaseKind.MongoDb => "MongoDB (TCP/IP)",
        DatabaseKind.Firebase => "Firebase / Cloud Firestore",
        DatabaseKind.Sqlite => "SQLite (arquivo local)",
        _ => kind.ToString()
    };

    public static Array All => Enum.GetValues(typeof(DatabaseKind));
}

public static class AiProviderInfo
{
    /// <summary>Provedores criados pela aplicacao. Os personalizados sao criados pelo usuario.</summary>
    public static readonly AiProviderKind[] Seeded =
    {
        AiProviderKind.ClaudeCode,
        AiProviderKind.ChatGpt,
        AiProviderKind.DeepSeek
    };

    public static string Display(AiProviderKind kind) => kind switch
    {
        AiProviderKind.ClaudeCode => "Claude Code (Anthropic)",
        AiProviderKind.ChatGpt => "ChatGPT (OpenAI)",
        AiProviderKind.DeepSeek => "DeepSeek",
        AiProviderKind.Custom => "Personalizado",
        _ => kind.ToString()
    };

    public static string DefaultBaseUrl(AiProviderKind kind) => kind switch
    {
        AiProviderKind.ClaudeCode => "https://api.anthropic.com/v1",
        AiProviderKind.ChatGpt => "https://api.openai.com/v1",
        AiProviderKind.DeepSeek => "https://api.deepseek.com/v1",
        _ => string.Empty
    };

    public static string DefaultModel(AiProviderKind kind) => kind switch
    {
        AiProviderKind.ClaudeCode => "claude-sonnet-4-5",
        AiProviderKind.ChatGpt => "gpt-4o",
        AiProviderKind.DeepSeek => "deepseek-chat",
        _ => string.Empty
    };

    /// <summary>Nome do provedor usado no catalogo de modelos.</summary>
    public static string CatalogProvider(AiProviderKind kind) => kind switch
    {
        AiProviderKind.ClaudeCode => "Anthropic",
        AiProviderKind.ChatGpt => "OpenAI",
        AiProviderKind.DeepSeek => "DeepSeek",
        _ => kind.ToString()
    };

    /// <summary>
    /// Nome do provedor no catalogo de modelos. Os provedores personalizados sao
    /// separados pelo nome dado pelo usuario, para nao misturarem seus modelos.
    /// </summary>
    public static string CatalogProvider(AiProviderConfig config)
        => config.Kind == AiProviderKind.Custom
            ? (string.IsNullOrWhiteSpace(config.DisplayName) ? "Personalizado" : config.DisplayName.Trim())
            : CatalogProvider(config.Kind);

    public static Array All => Seeded;
}

/// <summary>
/// Conexao com um servidor de banco. Um mesmo servidor pode atender varios
/// bancos de dados, por isso a conexao guarda uma lista de bancos.
/// Regras e pasta de codigo-fonte sao vinculadas a conexao (servidor).
/// </summary>
public sealed class ConnectionProfile
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DatabaseKind Kind { get; set; } = DatabaseKind.MySql;
    public string Host { get; set; } = "localhost";
    public int? Port { get; set; }

    /// <summary>Bancos de dados atendidos por este servidor (podem ser varios).</summary>
    public List<string> Databases { get; set; } = new();

    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>Pasta do projeto/codigo-fonte vinculado a esta conexao.</summary>
    public string SourceFolder { get; set; } = string.Empty;

    public string Comment { get; set; } = string.Empty;
    public string ExtraJson { get; set; } = "{}";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastTestUtc { get; set; }
    public bool? LastTestOk { get; set; }
    public string LastTestMessage { get; set; } = string.Empty;

    /// <summary>Resumo analitico da estrutura gerado pela IA (tela Estrutura).</summary>
    public string SchemaSummary { get; set; } = string.Empty;

    public DateTime? SchemaSummaryUtc { get; set; }

    public int EffectivePort => Port is > 0 ? Port.Value : DatabaseKindInfo.DefaultPort(Kind);

    public JsonBag Extra => new(ExtraJson);

    /// <summary>Primeiro banco da lista: usado nos drivers que conectam a um banco por vez.</summary>
    public string PrimaryDatabase => Databases.FirstOrDefault() ?? string.Empty;

    public string DatabasesDisplay => Databases.Count == 0 ? "(nenhum)" : string.Join("; ", Databases);

    public string Display => $"{Name} ({DatabaseKindInfo.Display(Kind)})";

    public string Target
    {
        get
        {
            if (Kind == DatabaseKind.Firebase)
            {
                var project = Extra.Get("ProjectId");
                return string.IsNullOrWhiteSpace(project) ? "(projeto nao informado)" : project!;
            }

            if (Kind == DatabaseKind.Sqlite)
                return string.IsNullOrWhiteSpace(Host) ? "(arquivo nao informado)" : Host;

            if (!string.IsNullOrWhiteSpace(ConnectionString))
                return "(connection string manual)";

            return $"{Host}:{EffectivePort}";
        }
    }

    public string TestDisplay => LastTestOk switch
    {
        true => "conectado",
        false => "falhou",
        _ => "nao testado"
    };

    public ConnectionProfile Clone() => new()
    {
        Id = Id,
        Name = Name,
        Kind = Kind,
        Host = Host,
        Port = Port,
        Databases = new List<string>(Databases),
        Username = Username,
        Password = Password,
        ConnectionString = ConnectionString,
        SourceFolder = SourceFolder,
        Comment = Comment,
        ExtraJson = ExtraJson,
        IsActive = IsActive,
        CreatedUtc = CreatedUtc,
        UpdatedUtc = UpdatedUtc,
        LastTestUtc = LastTestUtc,
        LastTestOk = LastTestOk,
        LastTestMessage = LastTestMessage,
        SchemaSummary = SchemaSummary,
        SchemaSummaryUtc = SchemaSummaryUtc
    };
}

public sealed class AiProviderConfig
{
    public long Id { get; set; }
    public AiProviderKind Kind { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string DefaultModel { get; set; } = string.Empty;
    public AiInvocationMode Mode { get; set; } = AiInvocationMode.Api;
    public int MaxTokens { get; set; } = 4096;
    public double Temperature { get; set; } = 0.2;
    public bool IsActive { get; set; } = true;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastTestUtc { get; set; }
    public bool? LastTestOk { get; set; }
    public string LastTestMessage { get; set; } = string.Empty;

    public string EffectiveBaseUrl => string.IsNullOrWhiteSpace(BaseUrl)
        ? AiProviderInfo.DefaultBaseUrl(Kind)
        : BaseUrl.TrimEnd('/');

    public string EffectiveModel => string.IsNullOrWhiteSpace(DefaultModel)
        ? AiProviderInfo.DefaultModel(Kind)
        : DefaultModel;

    public string Display => string.IsNullOrWhiteSpace(DisplayName)
        ? AiProviderInfo.Display(Kind)
        : DisplayName;

    public string ModeDisplay => Mode == AiInvocationMode.Cli ? "CLI (claude)" : "API";

    public string KeyStatus => string.IsNullOrWhiteSpace(ApiKey) ? "sem chave" : "configurada";

    public string TestDisplay => LastTestOk switch
    {
        true => "aprovada",
        false => "falhou",
        _ => "nao testada"
    };

    /// <summary>
    /// Pode ser usada nas telas de analise: precisa estar ativa e, no modo API, ter a
    /// chave cadastrada. O teste de chamada e opcional e serve apenas como diagnostico
    /// da configuracao; provedores configurados sem teste continuam disponiveis.
    /// </summary>
    public bool IsReady => IsActive
        && (Mode == AiInvocationMode.Cli || !string.IsNullOrWhiteSpace(ApiKey));
}

/// <summary>Regra de analise, sempre vinculada a uma conexao (servidor).</summary>
public sealed class AnalysisRule
{
    public long Id { get; set; }
    public long ConnectionId { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Tabela/colecao alvo; vazio significa valida para todo o banco.</summary>
    public string TableName { get; set; } = string.Empty;

    public RuleType RuleType { get; set; } = RuleType.UserDefined;
    public RuleSource Source { get; set; } = RuleSource.Manual;
    public string Prompt { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public string ScopeDisplay => string.IsNullOrWhiteSpace(TableName) ? "Todo o banco" : $"Tabela: {TableName}";

    public string OriginDisplay => Source switch
    {
        RuleSource.Schema => "Estrutura do banco",
        RuleSource.SourceCode => "Codigo-fonte",
        _ => "Manual"
    };
}

/// <summary>
/// Pergunta feita a IA para UMA conexao. Guarda tambem o resultado da ultima
/// execucao (SQL gerado e resposta da IA), no mesmo espirito da referencia do
/// RodrigoContabil: a IA responde com base nas regras da conexao e a resposta
/// fica salva na lista.
/// </summary>
public sealed class AnalysisQuestion
{
    public long Id { get; set; }
    public long ConnectionId { get; set; }

    /// <summary>Nome curto da consulta (exibido na lista).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Descricao opcional do objetivo da consulta.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Pergunta enviada a IA.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>SQL gerado pela IA na ultima execucao.</summary>
    public string SqlGenerated { get; set; } = string.Empty;

    /// <summary>Resposta da IA na ultima execucao.</summary>
    public string Answer { get; set; } = string.Empty;

    /// <summary>Provedor de IA usado na ultima execucao.</summary>
    public string ProviderName { get; set; } = string.Empty;

    /// <summary>Modelo de IA usado na ultima execucao.</summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>Instante da ultima execucao (nulo quando nunca executada).</summary>
    public DateTime? LastRunUtc { get; set; }

    public bool IsEnabled { get; set; } = true;
    public int SortOrder { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public string TextDisplay => Text.Replace(Environment.NewLine, " ");

    public string DescriptionDisplay => string.IsNullOrWhiteSpace(Description)
        ? "-"
        : Description.Replace(Environment.NewLine, " ");

    public string DataDisplay => (LastRunUtc ?? CreatedUtc).ToLocalTime().ToString("dd/MM/yyyy HH:mm");

    public string StatusDisplay => LastRunUtc is null ? "pendente" : "executada";

    public bool HasAnswer => !string.IsNullOrWhiteSpace(Answer);
}

public sealed class ModelCatalogEntry
{
    public long Id { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int? ContextLength { get; set; }
    public DateTime? ReleasedUtc { get; set; }
    public ModelSource Source { get; set; } = ModelSource.Static;
    public DateTime FetchedUtc { get; set; } = DateTime.UtcNow;
    public bool IsNew { get; set; }
    public string Notes { get; set; } = string.Empty;

    /// <summary>
    /// O modelo aceita o parametro "temperature"? Nulo quando a fonte nao informa.
    /// Modelos recentes (por exemplo os Claude 5) recusam o parametro com HTTP 400,
    /// e nesse caso a chamada deve omiti-lo para valer o padrao do provedor.
    /// </summary>
    public bool? SupportsTemperature { get; set; }

    public string SourceDisplay => Source == ModelSource.Live ? "Ao vivo" : "Embutido";
    public string ReleasedDisplay => ReleasedUtc?.ToString("yyyy-MM-dd") ?? "nao informado";
    public string ContextDisplay => ContextLength is > 0 ? $"{ContextLength:N0} tokens" : "-";
    public string NewDisplay => IsNew ? "NOVO" : string.Empty;
}

public sealed class AnalysisRun
{
    public long Id { get; set; }
    public long? ConnectionId { get; set; }
    public string ConnectionName { get; set; } = string.Empty;
    public long? ProviderId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string SchemaDigest { get; set; } = string.Empty;
    public string RulesDigest { get; set; } = string.Empty;
    public string ResultText { get; set; } = string.Empty;
    public long ElapsedMs { get; set; }
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public string StatusDisplay => Success ? "OK" : "Erro";
    public string ElapsedDisplay => $"{ElapsedMs / 1000.0:N1}s";
}
