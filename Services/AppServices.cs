using AskMyBase.Data;
using AskMyBase.Models;
using AskMyBase.Services.Database;

namespace AskMyBase.Services;

/// <summary>Ponto unico de acesso aos servicos da aplicacao, criado apos o desbloqueio da senha mestra.</summary>
public sealed class AppServices
{
    private static AppServices? _current;

    private AppServices(string databaseKey)
    {
        Database = new AppDatabase(databaseKey);
        Database.Initialize();

        Connections = new ConnectionRepository(Database);
        Providers = new AiProviderRepository(Database);
        Rules = new RuleRepository(Database);
        Questions = new QuestionRepository(Database);
        CatalogRepository = new ModelCatalogRepository(Database);
        Runs = new AnalysisRunRepository(Database);

        Providers.EnsureSeeded();

        Connectors = DatabaseConnectorFactory.CreateDefault();
        Catalog = new ModelCatalogService(CatalogRepository, Providers);
        Catalog.EnsureSeeded();

        RuleGenerator = new RuleGeneratorService(Rules);
        Analysis = new AnalysisService(Runs, Connectors);
        Company = new CompanyService(Database);
    }

    public static AppServices Current => _current
        ?? throw new InvalidOperationException("A aplicacao ainda nao foi desbloqueada com a senha mestra.");

    /// <summary>O cofre ja foi aberto com a senha mestra?</summary>
    public static bool IsUnlocked => _current is not null;

    public static AppServices Initialize(string databaseKey)
    {
        _current = new AppServices(databaseKey);
        return _current;
    }

    public AppDatabase Database { get; }
    public ConnectionRepository Connections { get; }
    public AiProviderRepository Providers { get; }
    public RuleRepository Rules { get; }
    public QuestionRepository Questions { get; }
    public ModelCatalogRepository CatalogRepository { get; }
    public AnalysisRunRepository Runs { get; }
    public DatabaseConnectorFactory Connectors { get; }
    public ModelCatalogService Catalog { get; }
    public RuleGeneratorService RuleGenerator { get; }
    public AnalysisService Analysis { get; }
    public CompanyService Company { get; }

    /// <summary>Conexao selecionada pelo usuario, compartilhada entre as telas.</summary>
    public ConnectionProfile? SelectedConnection { get; set; }

    /// <summary>Ultimo codigo-fonte lido, reaproveitado como contexto na analise.</summary>
    public SourceScanResult? LastScan { get; set; }
}
