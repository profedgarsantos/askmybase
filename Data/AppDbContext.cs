using System.Globalization;
using AskMyBase.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AskMyBase.Data;

/// <summary>Registro chave/valor de configuracoes da aplicacao.</summary>
public sealed class AppSetting
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

/// <summary>
/// Contexto EF Core do cofre local (SQLite criptografado com SQLCipher).
/// As classes de dominio sao mapeadas diretamente; propriedades calculadas
/// (Display, ScopeDisplay, etc.) sao ignoradas.
/// </summary>
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ConnectionProfile> Connections => Set<ConnectionProfile>();
    public DbSet<AiProviderConfig> AiProviders => Set<AiProviderConfig>();
    public DbSet<AnalysisRule> Rules => Set<AnalysisRule>();
    public DbSet<AnalysisQuestion> Questions => Set<AnalysisQuestion>();
    public DbSet<ModelCatalogEntry> ModelCatalog => Set<ModelCatalogEntry>();
    public DbSet<AnalysisRun> AnalysisRuns => Set<AnalysisRun>();
    public DbSet<AppSetting> Settings => Set<AppSetting>();

    /// <summary>
    /// Datas sao gravadas em ISO 8601 (round-trip, com UTC) e lidas sempre como UTC,
    /// preservando o Kind entre execucoes.
    /// </summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        // Conexao (servidor) com varios bancos: lista gravada como texto separado por ponto e virgula.
        var databasesConverter = new ValueConverter<List<string>, string>(
            list => string.Join("; ", list.Where(d => !string.IsNullOrWhiteSpace(d)).Select(d => d.Trim())),
            text => text.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList());

        var databasesComparer = new ValueComparer<List<string>>(
            (a, b) => a!.SequenceEqual(b!),
            v => v.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            v => v.ToList());

        model.Entity<ConnectionProfile>(b =>
        {
            b.ToTable("Connections");
            b.HasKey(x => x.Id);
            b.Property(x => x.Kind).HasConversion<string>();
            b.Property(x => x.Databases)
                .HasConversion(databasesConverter)
                .Metadata.SetValueComparer(databasesComparer);

            b.Ignore(x => x.EffectivePort);
            b.Ignore(x => x.Extra);
            b.Ignore(x => x.PrimaryDatabase);
            b.Ignore(x => x.DatabasesDisplay);
            b.Ignore(x => x.Display);
            b.Ignore(x => x.Target);
            b.Ignore(x => x.TestDisplay);
        });

        model.Entity<AiProviderConfig>(b =>
        {
            b.ToTable("AiProviders");
            b.HasKey(x => x.Id);
            // Sem indice unico em Kind: o usuario pode cadastrar varios provedores personalizados.
            b.Property(x => x.Kind).HasConversion<string>();
            b.Property(x => x.Mode).HasConversion<string>();

            b.Ignore(x => x.EffectiveBaseUrl);
            b.Ignore(x => x.EffectiveModel);
            b.Ignore(x => x.Display);
            b.Ignore(x => x.ModeDisplay);
            b.Ignore(x => x.KeyStatus);
            b.Ignore(x => x.TestDisplay);
            b.Ignore(x => x.IsReady);
        });

        model.Entity<AnalysisRule>(b =>
        {
            b.ToTable("Rules");
            b.HasKey(x => x.Id);
            b.Property(x => x.RuleType).HasConversion<string>();
            b.Property(x => x.Source).HasConversion<string>();
            b.HasIndex(x => x.ConnectionId);

            b.Ignore(x => x.ScopeDisplay);
            b.Ignore(x => x.OriginDisplay);
        });

        model.Entity<AnalysisQuestion>(b =>
        {
            b.ToTable("Questions");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.ConnectionId);

            b.Ignore(x => x.TextDisplay);
            b.Ignore(x => x.DescriptionDisplay);
            b.Ignore(x => x.DataDisplay);
            b.Ignore(x => x.StatusDisplay);
            b.Ignore(x => x.HasAnswer);
        });

        model.Entity<ModelCatalogEntry>(b =>
        {
            b.ToTable("ModelCatalog");
            b.HasKey(x => x.Id);
            b.HasIndex(x => new { x.Provider, x.ModelId }).IsUnique();
            b.Property(x => x.Source).HasConversion<string>();

            b.Ignore(x => x.SourceDisplay);
            b.Ignore(x => x.ReleasedDisplay);
            b.Ignore(x => x.ContextDisplay);
            b.Ignore(x => x.NewDisplay);
        });

        model.Entity<AnalysisRun>(b =>
        {
            b.ToTable("AnalysisRuns");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.ConnectionId);

            b.Ignore(x => x.StatusDisplay);
            b.Ignore(x => x.ElapsedDisplay);
        });

        model.Entity<AppSetting>(b =>
        {
            b.ToTable("AppSettings");
            b.HasKey(x => x.Key);
        });
    }
}

/// <summary>Grava DateTime em ISO 8601 (UTC) e le sempre como UTC.</summary>
internal sealed class UtcDateTimeConverter : ValueConverter<DateTime, string>
{
    public UtcDateTimeConverter() : base(
        value => value.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture),
        text => DateTime.Parse(text, CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal))
    {
    }
}

/// <summary>Grava DateTime? em ISO 8601 (UTC) e le sempre como UTC.</summary>
internal sealed class NullableUtcDateTimeConverter : ValueConverter<DateTime?, string?>
{
    public NullableUtcDateTimeConverter() : base(
        value => value.HasValue
            ? value.Value.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture)
            : null,
        text => string.IsNullOrEmpty(text)
            ? null
            : DateTime.Parse(text, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal))
    {
    }
}
