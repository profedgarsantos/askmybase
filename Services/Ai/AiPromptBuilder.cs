using System.Text;
using AskMyBase.Models;
using AskMyBase.Services.Database;

namespace AskMyBase.Services.Ai;

public sealed class SampleBlock
{
    public string Table { get; init; } = string.Empty;
    public string[] Columns { get; init; } = Array.Empty<string>();
    public List<string?[]> Rows { get; init; } = new();
    public bool Truncated { get; init; }
}

public static class AiPromptBuilder
{
    public static string BaseSystemPrompt =>
        "Voce e um analista senior de dados, auditoria e qualidade de bases de dados." + Environment.NewLine +
        "Siga estas diretrizes:" + Environment.NewLine +
        "- Responda sempre em portugues do Brasil, em Markdown, com titulos curtos." + Environment.NewLine +
        "- Use exclusivamente a estrutura, as amostras, o codigo-fonte e as regras fornecidas no contexto." + Environment.NewLine +
        "- Nunca invente tabelas, colunas ou valores que nao aparecam no contexto." + Environment.NewLine +
        "- Quando faltar informacao para concluir algo, diga isso explicitamente." + Environment.NewLine +
        "- Estruture a resposta em: Resumo, Achados (com severidade Alta/Media/Baixa), Evidencias e consultas " +
        "sugeridas (SQL quando o banco for relacional) e Recomendacoes praticas.";

    /// <summary>Monta o prompt de sistema, incluindo as regras habilitadas como restricoes.</summary>
    public static string BuildSystemPrompt(IEnumerable<AnalysisRule> rules, string? extraInstructions = null,
        DatabaseKind? kind = null)
    {
        var builder = new StringBuilder(BaseSystemPrompt);
        var list = rules.Where(r => r.IsEnabled).ToList();
        var scopeLabel = kind is { } k ? DatabaseKindInfo.ObjectLabel(k) : "tabela";

        builder.AppendLine();
        builder.AppendLine();

        if (list.Count > 0)
        {
            builder.AppendLine("REGRAS OBRIGATORIAS (valide e reporte cada uma delas):");

            for (var i = 0; i < list.Count; i++)
            {
                var rule = list[i];
                var scope = string.IsNullOrWhiteSpace(rule.TableName)
                    ? string.Empty
                    : $" [{scopeLabel} {rule.TableName}]";

                builder.AppendLine($"{i + 1}. {rule.Name}{scope} ({rule.OriginDisplay}): {rule.Prompt}");
            }
        }
        else
        {
            builder.AppendLine("Nenhuma regra especifica foi configurada; faca uma analise tecnica geral da base.");
        }

        if (!string.IsNullOrWhiteSpace(extraInstructions))
        {
            builder.AppendLine();
            builder.AppendLine("INSTRUCOES ADICIONAIS:");
            builder.AppendLine(extraInstructions);
        }

        return builder.ToString();
    }

    /// <summary>Monta o prompt do usuario com estrutura, amostras, codigo-fonte, perguntas e a pergunta.</summary>
    public static string BuildUserPrompt(string question, DatabaseSchema? schema,
        IReadOnlyList<SampleBlock> samples, string? sourceCodeDigest = null,
        IReadOnlyList<AnalysisQuestion>? questions = null, int maxChars = 220_000)
    {
        var builder = new StringBuilder();

        if (schema is not null)
        {
            builder.AppendLine("== ESTRUTURA DO BANCO ==");
            builder.AppendLine(schema.ToPromptDigest());
            builder.AppendLine();
        }

        foreach (var sample in samples)
        {
            builder.AppendLine($"== AMOSTRA DE DADOS: {sample.Table} ==");

            if (sample.Columns.Length > 0)
                builder.AppendLine(string.Join(" | ", sample.Columns));

            foreach (var row in sample.Rows)
                builder.AppendLine(string.Join(" | ", row.Select(v => v ?? "NULL")));

            if (sample.Truncated)
                builder.AppendLine("(amostra truncada)");

            builder.AppendLine();

            if (builder.Length > maxChars)
            {
                builder.AppendLine("(contexto truncado por limite de tamanho)");
                break;
            }
        }

        if (!string.IsNullOrWhiteSpace(sourceCodeDigest))
        {
            builder.AppendLine("== CODIGO-FONTE DO PROJETO DO USUARIO ==");
            builder.AppendLine(sourceCodeDigest);
            builder.AppendLine();
        }

        var activeQuestions = questions?.Where(q => q.IsEnabled && !string.IsNullOrWhiteSpace(q.Text)).ToList();

        if (activeQuestions is { Count: > 0 })
        {
            builder.AppendLine("== PERGUNTAS A RESPONDER ==");

            for (var i = 0; i < activeQuestions.Count; i++)
                builder.AppendLine($"{i + 1}. {activeQuestions[i].Text.Trim()}");

            builder.AppendLine();
        }

        builder.AppendLine("== SOLICITACAO ==");
        builder.AppendLine(string.IsNullOrWhiteSpace(question)
            ? "Analise a base de dados considerando a estrutura, as amostras e as regras configuradas."
            : question);

        var text = builder.ToString();
        return text.Length > maxChars ? text[..maxChars] + Environment.NewLine + "(contexto truncado)" : text;
    }

    /// <summary>
    /// Prompt de sistema da etapa 1 (geracao de SQL): a IA deve devolver somente
    /// uma consulta SELECT, respeitando a estrutura e as regras da conexao.
    /// </summary>
    public static string BuildSqlSystemPrompt(IEnumerable<AnalysisRule> rules, string? extraInstructions = null)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Voce e um especialista em SQL. A partir da pergunta do usuario, da estrutura do banco");
        builder.AppendLine("e das regras de negocio fornecidas, escreva UMA consulta SQL de leitura.");
        builder.AppendLine("Regras obrigatorias:");
        builder.AppendLine("- Responda SOMENTE com o SQL, sem explicacoes e sem blocos de codigo Markdown.");
        builder.AppendLine("- Use apenas SELECT. Nunca use INSERT, UPDATE, DELETE, DROP, ALTER ou comandos de escrita.");
        builder.AppendLine("- Use exatamente as tabelas e colunas que aparecem no contexto; nao invente nomes.");
        builder.AppendLine("- Se a pergunta nao puder ser respondida com uma consulta, responda apenas com a palavra: NENHUMA.");

        var list = rules.Where(r => r.IsEnabled).ToList();

        if (list.Count > 0)
        {
            builder.AppendLine();
            builder.AppendLine("REGRAS DE NEGOCIO (aplicar na consulta):");

            for (var i = 0; i < list.Count; i++)
            {
                var rule = list[i];
                var scope = string.IsNullOrWhiteSpace(rule.TableName)
                    ? string.Empty
                    : $" [tabela {rule.TableName}]";

                builder.AppendLine($"{i + 1}. {rule.Name}{scope}: {rule.Prompt}");
            }
        }

        if (!string.IsNullOrWhiteSpace(extraInstructions))
        {
            builder.AppendLine();
            builder.AppendLine("INSTRUCOES ADICIONAIS:");
            builder.AppendLine(extraInstructions);
        }

        return builder.ToString();
    }

    /// <summary>Prompt do usuario da etapa 1: estrutura, amostras e a pergunta a consultar.</summary>
    public static string BuildSqlUserPrompt(string question, DatabaseSchema? schema,
        IReadOnlyList<SampleBlock> samples, string? sourceCodeDigest = null, int maxChars = 160_000)
    {
        var builder = new StringBuilder();

        if (schema is not null)
        {
            builder.AppendLine("== ESTRUTURA DO BANCO ==");
            builder.AppendLine(schema.ToPromptDigest());
            builder.AppendLine();
        }

        foreach (var sample in samples)
        {
            builder.AppendLine($"== AMOSTRA DE DADOS: {sample.Table} ==");

            if (sample.Columns.Length > 0)
                builder.AppendLine(string.Join(" | ", sample.Columns));

            foreach (var row in sample.Rows)
                builder.AppendLine(string.Join(" | ", row.Select(v => v ?? "NULL")));

            builder.AppendLine();

            if (builder.Length > maxChars)
                break;
        }

        if (!string.IsNullOrWhiteSpace(sourceCodeDigest))
        {
            builder.AppendLine("== CODIGO-FONTE DO PROJETO DO USUARIO ==");
            builder.AppendLine(sourceCodeDigest);
            builder.AppendLine();
        }

        builder.AppendLine("== PERGUNTA ==");
        builder.AppendLine(string.IsNullOrWhiteSpace(question) ? "(sem pergunta)" : question);
        builder.AppendLine();
        builder.AppendLine("Responda somente com a consulta SQL.");

        var text = builder.ToString();
        return text.Length > maxChars ? text[..maxChars] : text;
    }

    /// <summary>Prompt do usuario da etapa 2: a IA analisa o resultado da consulta executada.</summary>
    public static string BuildAnswerPrompt(string question, string sql, string dataResult,
        DatabaseKind? kind = null, int maxChars = 200_000)
    {
        var noSql = kind is { } k && DatabaseKindInfo.IsNoSql(k);

        var builder = new StringBuilder();
        builder.AppendLine("== PERGUNTA DO USUARIO ==");
        builder.AppendLine(string.IsNullOrWhiteSpace(question) ? "(sem pergunta)" : question);
        builder.AppendLine();
        builder.AppendLine(noSql ? "== CONSULTA EXECUTADA ==" : "== SQL EXECUTADO ==");
        builder.AppendLine(string.IsNullOrWhiteSpace(sql) ? "(nenhuma consulta gerada)" : sql);
        builder.AppendLine();
        builder.AppendLine("== RESULTADO DA CONSULTA ==");
        builder.AppendLine(string.IsNullOrWhiteSpace(dataResult) ? "(sem dados retornados)" : dataResult);
        builder.AppendLine();
        builder.AppendLine("Responda a pergunta do usuario com base no resultado acima, validando tambem as regras fornecidas.");

        var text = builder.ToString();
        return text.Length > maxChars ? text[..maxChars] : text;
    }

    /// <summary>
    /// Prompt de sistema do fluxo NoSQL: o banco nao usa SQL, entao a IA responde com
    /// base na estrutura (colecoes/campos), nas amostras de documentos e nas regras.
    /// </summary>
    public static string BuildNoSqlSystemPrompt(IEnumerable<AnalysisRule> rules, string? extraInstructions = null)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Voce e um especialista em bancos NoSQL orientados a documentos (MongoDB e Cloud Firestore).");
        builder.AppendLine("O banco desta conexao NAO usa SQL, tabelas, colunas relacionais nem chaves estrangeiras:");
        builder.AppendLine("trabalhe sempre com colecoes, campos e documentos.");
        builder.AppendLine("Regras obrigatorias:");
        builder.AppendLine("- NUNCA gere, sugira ou mencione consultas SQL; SQL nao se aplica a este banco.");
        builder.AppendLine("- Baseie-se somente na estrutura, nas amostras de documentos e nas regras fornecidas no contexto.");
        builder.AppendLine("- Nao invente colecoes, campos ou valores que nao aparecam no contexto.");
        builder.AppendLine("- Quando faltar informacao para concluir algo, diga isso explicitamente.");
        builder.AppendLine();
        builder.AppendLine("Responda em portugues do Brasil, em Markdown, com titulos curtos e as secoes:");
        builder.AppendLine("Resumo, Achados (com severidade Alta/Media/Baixa), Evidencias e Recomendacoes praticas.");

        var list = rules.Where(r => r.IsEnabled).ToList();

        if (list.Count > 0)
        {
            builder.AppendLine();
            builder.AppendLine("REGRAS OBRIGATORIAS (valide e reporte cada uma delas):");

            for (var i = 0; i < list.Count; i++)
            {
                var rule = list[i];
                var scope = string.IsNullOrWhiteSpace(rule.TableName)
                    ? string.Empty
                    : $" [colecao {rule.TableName}]";

                builder.AppendLine($"{i + 1}. {rule.Name}{scope} ({rule.OriginDisplay}): {rule.Prompt}");
            }
        }
        else
        {
            builder.AppendLine();
            builder.AppendLine("Nenhuma regra especifica foi configurada; faca uma analise tecnica geral da base.");
        }

        if (!string.IsNullOrWhiteSpace(extraInstructions))
        {
            builder.AppendLine();
            builder.AppendLine("INSTRUCOES ADICIONAIS:");
            builder.AppendLine(extraInstructions);
        }

        return builder.ToString();
    }

    /// <summary>Prompt do usuario do fluxo NoSQL: estrutura, amostras de documentos e a pergunta.</summary>
    public static string BuildNoSqlUserPrompt(string question, DatabaseSchema? schema,
        IReadOnlyList<SampleBlock> samples, string? sourceCodeDigest = null, int maxChars = 160_000)
    {
        var builder = new StringBuilder();

        if (schema is not null)
        {
            builder.AppendLine("== ESTRUTURA DO BANCO NOSQL ==");
            builder.AppendLine(schema.ToPromptDigest());
            builder.AppendLine();
        }

        foreach (var sample in samples)
        {
            builder.AppendLine($"== AMOSTRA DE DOCUMENTOS: {sample.Table} ==");

            if (sample.Columns.Length > 0)
                builder.AppendLine(string.Join(" | ", sample.Columns));

            foreach (var row in sample.Rows)
                builder.AppendLine(string.Join(" | ", row.Select(v => v ?? "NULL")));

            builder.AppendLine();

            if (builder.Length > maxChars)
                break;
        }

        if (!string.IsNullOrWhiteSpace(sourceCodeDigest))
        {
            builder.AppendLine("== CODIGO-FONTE DO PROJETO DO USUARIO ==");
            builder.AppendLine(sourceCodeDigest);
            builder.AppendLine();
        }

        builder.AppendLine("== PERGUNTA ==");
        builder.AppendLine(string.IsNullOrWhiteSpace(question) ? "(sem pergunta)" : question);
        builder.AppendLine();
        builder.AppendLine("Responda a pergunta usando a estrutura, os documentos de amostra e as regras. Nao gere SQL.");

        var text = builder.ToString();
        return text.Length > maxChars ? text[..maxChars] : text;
    }

    /// <summary>
    /// Prompt que transforma a estrutura do banco em um resumo analitico elaborado.
    /// A estrutura ja inclui as chaves estrangeiras lidas do banco, por isso o resumo
    /// descreve os relacionamentos e nao apenas as tabelas e colunas.
    /// </summary>
    public static string BuildSchemaSummaryPrompt(DatabaseSchema schema, int maxChars = 60_000)
    {
        var noSql = schema.IsNoSql;

        var builder = new StringBuilder();
        builder.AppendLine(noSql
            ? "Analise a estrutura do banco NoSQL orientado a documentos abaixo (colecoes e campos, inferidos"
              + " por amostragem de documentos) e produza um resumo analitico elaborado, em Markdown."
            : "Analise a estrutura do banco relacional abaixo (tabelas, colunas, chaves primarias e"
              + " relacionamentos declarados) e produza um resumo analitico elaborado, em Markdown.");
        builder.AppendLine();
        builder.AppendLine("Organize a resposta exatamente nestas secoes:");
        builder.AppendLine("## Visao geral");
        builder.AppendLine("## Entidades principais");
        builder.AppendLine(noSql
            ? "## Referencias entre colecoes"
            : "## Relacionamentos e integridade referencial");
        builder.AppendLine("## Regras de negocio implicitas");
        builder.AppendLine("## Riscos e inconsistencias");
        builder.AppendLine("## Recomendacoes");
        builder.AppendLine();
        builder.AppendLine("Diretrizes:");
        builder.AppendLine(noSql
            ? "- Baseie-se SOMENTE no que a estrutura mostra; nao invente colecoes, campos ou valores."
            : "- Baseie-se SOMENTE no que a estrutura mostra; nao invente tabelas, colunas ou valores.");

        if (noSql)
        {
            builder.AppendLine("- Trate tudo como colecoes e documentos (nunca tabelas, colunas ou SQL).");
            builder.AppendLine("- Em \"Referencias entre colecoes\", aponte campos que guardam ids/referencias e o vinculo");
            builder.AppendLine("  provavel entre colecoes; o NoSQL nao declara chaves estrangeiras, entao registre como inferencia.");
            builder.AppendLine("- Aponte colecoes sem o campo _id/Id, campos sempre presentes, dominios de valor provaveis e");
            builder.AppendLine("  campos sensiveis (dados pessoais e LGPD).");
        }
        else
        {
            builder.AppendLine("- Em \"Relacionamentos\", explique cada chave estrangeira (quem aponta para quem) e classifique");
            builder.AppendLine("  o vinculo como 1:1, 1:N ou N:N, apontando tambem tabelas sem chave estrangeira declarada.");
            builder.AppendLine("- Aponte tabelas sem chave primaria, colunas obrigatorias, dominios de valor provaveis e campos");
            builder.AppendLine("  sensiveis (dados pessoais e LGPD).");
        }

        builder.AppendLine("- Descreva as regras de negocio que a modelagem sugere, sem listar novamente todas as colunas/campos.");
        builder.AppendLine("- Escreva em portugues do Brasil, de forma direta, tecnica e util para quem vai criar regras de auditoria.");
        builder.AppendLine();
        builder.AppendLine(noSql ? "== ESTRUTURA DO BANCO NOSQL ==" : "== ESTRUTURA DO BANCO ==");
        builder.AppendLine(schema.ToPromptDigest(maxChars));
        return builder.ToString();
    }

    /// <summary>
    /// Prompt que transforma o resumo analitico da estrutura (gerado antes pela IA) e,
    /// quando existir, o codigo-fonte do projeto em regras de validacao configuraveis.
    /// </summary>
    public static string BuildRuleExtractionPrompt(string schemaSummary, string? sourceDigest, int maxRules)
    {
        var hasSource = !string.IsNullOrWhiteSpace(sourceDigest);

        var builder = new StringBuilder();
        builder.AppendLine("Abaixo esta o resumo analitico da estrutura de um banco de dados"
            + (hasSource ? " e o codigo-fonte do sistema que o utiliza." : "."));
        builder.AppendLine();
        builder.AppendLine("Proponha no maximo " + maxRules + " regras de validacao objetivas, aproveitando os");
        builder.AppendLine("relacionamentos, as chaves, os riscos e as inconsistencias apontados no resumo");
        builder.AppendLine("(integridade referencial e orfaos, obrigatoriedade, dominios de valor, datas, valores");
        builder.AppendLine("monetarios, duplicidades e consistencia entre tabelas relacionadas)");

        if (hasSource)
        {
            builder.AppendLine("e tambem o que o codigo-fonte revela (validacoes, campos obrigatorios, formatos, faixas,");
            builder.AppendLine("permissoes e fluxos), ligando cada regra a tabela correspondente do banco quando possivel.");
        }
        else
        {
            builder.AppendLine(".");
        }

        builder.AppendLine("Nao repita a mesma validacao em duas regras.");
        builder.AppendLine();
        builder.AppendLine("Responda SOMENTE com um array JSON, sem texto extra, no formato:");
        builder.AppendLine("[{\"name\": \"Nome curto da regra\", \"table\": \"nome_da_tabela_ou_vazio\", \"prompt\": \"instrucao objetiva de validacao\"}]");
        builder.AppendLine();
        builder.AppendLine("Use exatamente estas chaves, em ingles e minusculas: \"name\", \"table\" e \"prompt\".");
        builder.AppendLine("Em \"table\", informe a tabela correspondente; em banco NoSQL (MongoDB/Firestore), a colecao.");
        builder.AppendLine("Deixe \"table\" vazio quando a regra valer para todo o banco.");
        builder.AppendLine();
        builder.AppendLine("== RESUMO DA ESTRUTURA ==");
        builder.AppendLine(schemaSummary);

        if (hasSource)
        {
            builder.AppendLine();
            builder.AppendLine("== CODIGO-FONTE DO PROJETO ==");
            builder.AppendLine(sourceDigest);
        }

        return builder.ToString();
    }

    /// <summary>Prompt usado para extrair regras a partir do codigo-fonte do projeto do usuario.</summary>
    public static string BuildSourceRuleExtractionPrompt(string sourceDigest, int maxRules)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Analise o codigo-fonte abaixo e identifique as regras de negocio e de validacao de dados que o");
        builder.AppendLine("sistema aplica (campos obrigatorios, formatos, faixas, enums, relacionamentos, permissoes,");
        builder.AppendLine("regras fiscais/contabeis, etc).");
        builder.AppendLine();
        builder.AppendLine("Responda SOMENTE com um array JSON, sem texto extra, no formato:");
        builder.AppendLine("[{\"name\": \"Nome curto da regra\", \"table\": \"tabela_ou_entidade_ou_vazio\", \"prompt\": \"instrucao objetiva de validacao\"}]");
        builder.AppendLine();
        builder.AppendLine("Use exatamente estas chaves, em ingles e minusculas: \"name\", \"table\" e \"prompt\".");
        builder.AppendLine("Em \"table\", informe a tabela/entidade correspondente; em banco NoSQL (MongoDB/Firestore), a colecao.");
        builder.AppendLine();
        builder.AppendLine("Limite: " + maxRules + " regras.");
        builder.AppendLine();
        builder.AppendLine("== CODIGO-FONTE ==");
        builder.AppendLine(sourceDigest);
        return builder.ToString();
    }
}
