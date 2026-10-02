using System.Diagnostics;
using System.Text;
using AskMyBase.Models;

namespace AskMyBase.Services.Database;

public sealed class TestResult
{
    public bool Ok { get; init; }
    public string Message { get; init; } = string.Empty;
    public long ElapsedMs { get; init; }

    public static TestResult Success(long elapsedMs, string message = "Conexao estabelecida com sucesso.")
        => new() { Ok = true, Message = message, ElapsedMs = elapsedMs };

    public static TestResult Failure(Exception ex, long elapsedMs)
        => new() { Ok = false, Message = ex.Message, ElapsedMs = elapsedMs };
}

public sealed class SchemaColumnInfo
{
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsNullable { get; set; } = true;
    public bool IsPrimaryKey { get; set; }
    public long? MaxLength { get; set; }

    /// <summary>Coluna que participa de uma chave estrangeira declarada no banco.</summary>
    public bool IsForeignKey { get; set; }

    /// <summary>Destino da chave estrangeira, no formato "tabela.coluna".</summary>
    public string ReferencedTarget { get; set; } = string.Empty;

    public string TypeDisplay => MaxLength is > 0 and < 1_000_000
        ? $"{DataType}({MaxLength})"
        : DataType;
}

/// <summary>Chave estrangeira declarada no banco: liga uma coluna a outra tabela.</summary>
public sealed class SchemaForeignKeyInfo
{
    public string Name { get; set; } = string.Empty;
    public string ColumnName { get; set; } = string.Empty;
    public string ReferencedSchema { get; set; } = string.Empty;
    public string ReferencedTable { get; set; } = string.Empty;
    public string ReferencedColumn { get; set; } = string.Empty;

    public string ReferencedFullName => string.IsNullOrWhiteSpace(ReferencedSchema)
        ? ReferencedTable
        : $"{ReferencedSchema}.{ReferencedTable}";

    public string Display => $"{ColumnName} -> {ReferencedFullName}.{ReferencedColumn}";
}

public sealed class SchemaTableInfo
{
    public string Name { get; set; } = string.Empty;
    public string SchemaName { get; set; } = string.Empty;
    public string ObjectType { get; set; } = "tabela";
    public long? RowCount { get; set; }
    public List<SchemaColumnInfo> Columns { get; set; } = new();

    /// <summary>Chaves estrangeiras declaradas nesta tabela (os relacionamentos do banco).</summary>
    public List<SchemaForeignKeyInfo> ForeignKeys { get; set; } = new();

    public string FullName => string.IsNullOrWhiteSpace(SchemaName) ? Name : $"{SchemaName}.{Name}";
}

public sealed class DatabaseSchema
{
    public string Database { get; set; } = string.Empty;
    public DatabaseKind Kind { get; set; }
    public DateTime ReadUtc { get; set; } = DateTime.UtcNow;
    public List<SchemaTableInfo> Tables { get; set; } = new();

    public int ColumnCount => Tables.Sum(t => t.Columns.Count);

    /// <summary>Total de relacionamentos (chaves estrangeiras) declarados no banco.</summary>
    public int RelationshipCount => Tables.Sum(t => t.ForeignKeys.Count);

    public string Summary =>
        $"{DatabaseKindInfo.Display(Kind)} - banco '{Database}' - {Tables.Count} objetos, "
        + $"{ColumnCount} colunas, {RelationshipCount} relacionamento(s)";

    /// <summary>Banco NoSQL orientado a documentos (MongoDB/Firestore).</summary>
    public bool IsNoSql => DatabaseKindInfo.IsNoSql(Kind);

    /// <summary>
    /// Texto enviado a IA descrevendo a estrutura, com corte de tamanho. O vocabulario
    /// acompanha o tipo do banco: relacionais usam tabelas/colunas/chaves (PK, FK),
    /// NoSQL usa colecoes/campos/documentos.
    /// </summary>
    public string ToPromptDigest(int maxChars = 60_000)
    {
        var noSql = IsNoSql;
        var builder = new StringBuilder();
        builder.AppendLine($"Banco: {Database} ({DatabaseKindInfo.Display(Kind)})");
        builder.AppendLine(noSql
            ? "Banco NoSQL orientado a documentos: colecoes e campos, sem chaves estrangeiras declaradas e sem SQL."
            : $"Relacionamentos declarados no banco: {RelationshipCount}");

        foreach (var table in Tables)
        {
            var objectType = string.IsNullOrWhiteSpace(table.ObjectType)
                ? DatabaseKindInfo.ObjectLabel(Kind)
                : table.ObjectType;

            var rows = table.RowCount is >= 0
                ? $", ~{table.RowCount:N0} {DatabaseKindInfo.RowLabel(Kind)}(s)"
                : string.Empty;

            builder.AppendLine();
            builder.AppendLine($"{objectType.ToUpperInvariant()} {table.FullName}{rows}");

            foreach (var column in table.Columns)
            {
                if (noSql)
                {
                    var marker = column.IsPrimaryKey ? " [id]" : column.IsNullable ? string.Empty : " [obrigatorio]";
                    builder.AppendLine($"  - {column.Name}: {column.TypeDisplay}{marker}");
                    continue;
                }

                var flags = new List<string>();
                flags.Add(column.IsNullable ? "NULL" : "NOT NULL");
                if (column.IsPrimaryKey)
                    flags.Add("PK");
                if (column.IsForeignKey)
                    flags.Add("FK -> " + column.ReferencedTarget);

                builder.AppendLine($"  - {column.Name}: {column.TypeDisplay} [{string.Join(", ", flags)}]");
            }

            if (!noSql && table.ForeignKeys.Count > 0)
            {
                builder.AppendLine("  RELACIONAMENTOS:");

                foreach (var foreignKey in table.ForeignKeys)
                    builder.AppendLine($"    - {foreignKey.Display}");
            }

            if (builder.Length > maxChars)
            {
                builder.AppendLine();
                builder.AppendLine("... (estrutura truncada por limite de tamanho) ...");
                break;
            }
        }

        return builder.ToString();
    }
}

public sealed class QueryResult
{
    public bool Ok { get; init; }
    public string Message { get; init; } = string.Empty;
    public string[] Columns { get; init; } = Array.Empty<string>();
    public List<string?[]> Rows { get; init; } = new();
    public long ElapsedMs { get; init; }
    public bool Truncated { get; init; }
}

internal static class ValueConvert
{
    public static long? ToLong(object? value)
    {
        if (value is null || value is DBNull)
            return null;

        return value switch
        {
            long l => l,
            int i => i,
            short s => s,
            byte b => b,
            decimal d => (long)d,
            double db => (long)db,
            float f => (long)f,
            string str when long.TryParse(str, out var parsed) => parsed,
            _ => null
        };
    }

    public static bool ToBool(object? value)
        => value switch
        {
            null or DBNull => false,
            bool b => b,
            string s => s.Equals("YES", StringComparison.OrdinalIgnoreCase)
                        || s.Equals("TRUE", StringComparison.OrdinalIgnoreCase)
                        || s == "1",
            long l => l != 0,
            int i => i != 0,
            _ => false
        };

    public static string ToText(object? value)
    {
        if (value is null || value is DBNull)
            return string.Empty;

        return value switch
        {
            string s => s,
            DateTime dt => dt.ToString("yyyy-MM-dd HH:mm:ss"),
            byte[] bytes => $"<{bytes.Length} bytes>",
            _ => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty
        };
    }

    public static long MillisecondsSince(Stopwatch watch) => (long)watch.Elapsed.TotalMilliseconds;
}
