using System.Text;
using AskMyBase.Models;
using AskMyBase.Services;
using AskMyBase.Services.Ai;
using AskMyBase.Services.Database;

namespace AskMyBase.Core;

/// <summary>
/// Diagnostico executavel (AskMyBase.exe --selftest). Cria o cofre numa pasta
/// temporaria, exercita os servicos e grava um relatorio.
/// Nao abre janelas e nao depende de servidores de banco reais.
/// </summary>
public static class SelfTest
{
    public static int Run(string reportPath)
    {
        var report = new List<string>();
        var failures = 0;

        void Step(string name, Action action)
        {
            try
            {
                action();
                report.Add("PASS  " + name);
            }
            catch (Exception ex)
            {
                failures++;
                report.Add($"FALHA {name} -> {ex.GetType().Name}: {ex.Message}");
            }
        }

        report.Add("AskMyBase - auto-teste " + DateTime.Now.ToString("u"));
        report.Add("Pasta de dados : " + AppPaths.Root);
        report.Add("");

        var databaseKey = string.Empty;

        Step("Criar cofre de senha mestra (PBKDF2)", () =>
        {
            // O cofre e recriado a cada execucao: sem apagar o banco anterior a nova
            // senha (com outro sal) nao consegue abrir o SQLite criptografado.
            if (File.Exists(AppPaths.MasterFile))
                File.Delete(AppPaths.MasterFile);

            if (File.Exists(AppPaths.DatabaseFile))
                File.Delete(AppPaths.DatabaseFile);

            databaseKey = MasterKeyStore.Create("selftest-123456");

            if (databaseKey.Length != 64)
                throw new InvalidOperationException("Chave derivada inesperada.");
        });

        Step("Aceitar a senha correta", () =>
        {
            if (!MasterKeyStore.TryUnlock("selftest-123456", out var key, out var error))
                throw new InvalidOperationException(error);

            if (key != databaseKey)
                throw new InvalidOperationException("Chave divergente ao reabrir o cofre.");
        });

        Step("Recusar a senha incorreta", () =>
        {
            if (MasterKeyStore.TryUnlock("senha-errada", out _, out _))
                throw new InvalidOperationException("A senha incorreta foi aceita.");
        });

        Step("Abrir o SQLite criptografado (SQLCipher)", () => AppServices.Initialize(databaseKey));

        Step("Recusar chave errada no banco criptografado", () =>
        {
            try
            {
                new AskMyBase.Data.AppDatabase(new string('A', 64)).Initialize();
                throw new InvalidOperationException("O banco abriu com uma chave invalida.");
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                // Esperado: arquivo ilegivel sem a chave correta.
            }
        });

        Step("Lembrar a senha mestra (DPAPI do Windows)", () =>
        {
            CredentialStore.Clear();

            if (CredentialStore.HasSaved)
                throw new InvalidOperationException("O arquivo de senha lembrada nao foi removido.");

            CredentialStore.Save(databaseKey);

            if (!CredentialStore.HasSaved || !CredentialStore.TryLoad(out var loaded))
                throw new InvalidOperationException("A senha lembrada nao foi lida.");

            if (loaded != databaseKey)
                throw new InvalidOperationException("A chave lembrada divergiu.");

            CredentialStore.Clear();
        });

        Step("Alterar a senha mestra (rekey do SQLCipher)", () =>
        {
            if (!MasterKeyStore.ChangePassword("selftest-123456", "nova-senha-654321",
                    out var newKey, out var error))
                throw new InvalidOperationException(error);

            if (MasterKeyStore.TryUnlock("selftest-123456", out _, out _))
                throw new InvalidOperationException("A senha antiga continuou valida.");

            if (!MasterKeyStore.TryUnlock("nova-senha-654321", out var reopened, out error))
                throw new InvalidOperationException(error);

            if (reopened != newKey)
                throw new InvalidOperationException("Chave divergente apos a troca de senha.");

            // O banco precisa continuar legivel com a nova chave.
            AppServices.Initialize(newKey);

            if (AppServices.Current.Providers.GetAll().Count != 3)
                throw new InvalidOperationException("O banco nao abriu com a nova chave.");
        });

        Step("Semear os tres provedores de IA", () =>
        {
            var providers = AppServices.Current.Providers.GetAll();

            if (providers.Count != 3)
                throw new InvalidOperationException("Provedores encontrados: " + providers.Count);

            foreach (AiProviderKind kind in AiProviderInfo.All)
            {
                if (AppServices.Current.Providers.GetByKind(kind) is null)
                    throw new InvalidOperationException("Provedor ausente: " + kind);
            }
        });

        Step("Catalogo de modelos com lista embutida", () =>
        {
            var total = AppServices.Current.Catalog.GetAll().Count;

            // O catalogo embutido cobre apenas os tres provedores usados (OpenAI,
            // Anthropic e DeepSeek), por isso o limite e menor que o de antes.
            if (total < 10)
                throw new InvalidOperationException("Catalogo embutido muito pequeno: " + total);
        });

        var connectionId = 0L;

        Step("Gravar e ler conexao (com senha)", () =>
        {
            connectionId = AppServices.Current.Connections.Insert(new ConnectionProfile
            {
                Name = "Teste MySQL",
                Kind = DatabaseKind.MySql,
                Host = "localhost",
                Port = 3306,
                Databases = new List<string> { "demo" },
                Username = "root",
                Password = "s3nha-secreta",
                SourceFolder = ProjectFolder(),
                ExtraJson = new JsonBag().Set("SslMode", "Preferred").ToJson()
            });

            var loaded = AppServices.Current.Connections.Get(connectionId)
                         ?? throw new InvalidOperationException("Conexao nao foi lida.");

            if (loaded.Password != "s3nha-secreta" || loaded.Kind != DatabaseKind.MySql)
                throw new InvalidOperationException("Campos divergentes apos a leitura.");

            if (loaded.Extra.Get("SslMode") != "Preferred")
                throw new InvalidOperationException("Campo extra nao preservado.");

            AppServices.Current.Connections.UpdateTestResult(connectionId, true, "ok");
        });

        Step("Gerar regras a partir da estrutura", () =>
        {
            var count = AppServices.Current.RuleGenerator.GenerateFromSchema(FakeSchema(), connectionId);

            if (count < 8)
                throw new InvalidOperationException("Regras geradas: " + count);
        });

        Step("Selecionar regras da conexao", () =>
        {
            if (!AppServices.Current.Rules.GetByConnection(connectionId).Any(r => r.IsEnabled))
                throw new InvalidOperationException("Nenhuma regra aplicavel.");
        });

        Step("Gravar e ler perguntas da conexao", () =>
        {
            AppServices.Current.Questions.Insert(new AnalysisQuestion
            {
                ConnectionId = connectionId,
                Name = "Resumo geral",
                Description = "Visao geral dos dados",
                Text = "Resuma a situacao dos dados.",
                SqlGenerated = "SELECT COUNT(*) FROM lancamentos",
                Answer = "Ha 10 lancamentos.",
                ProviderName = "DeepSeek",
                Model = "deepseek-chat",
                LastRunUtc = DateTime.UtcNow,
                SortOrder = 1
            });

            var questions = AppServices.Current.Questions.GetByConnection(connectionId);

            if (questions.Count != 1 || questions[0].Name != "Resumo geral")
                throw new InvalidOperationException("Pergunta nao foi lida.");

            if (questions[0].Answer != "Ha 10 lancamentos." || questions[0].LastRunUtc is null)
                throw new InvalidOperationException("Resposta da IA nao foi preservada.");
        });

        Step("Interpretar regras em JSON devolvidas pela IA", () =>
        {
            const string payload =
                "Aqui vao as regras:\n```json\n[{\"name\":\"Valor nao negativo\",\"table\":\"lancamentos\","
                + "\"prompt\":\"Nenhum valor pode ser negativo.\"},{\"name\":\"CPF valido\",\"table\":\"\","
                + "\"prompt\":\"CPF deve ter digitos verificadores validos.\"}]\n```";

            var rules = RuleGeneratorService.ParseRules(payload);

            if (rules.Count != 2)
                throw new InvalidOperationException("Regras interpretadas: " + rules.Count);

            // Variacoes comuns da IA: array dentro de objeto, campos em portugues,
            // virgula final e nome de campo alternativo.
            const string variant =
                "{\"regras\":[\n  {\"nome\":\"Saldo coerente\",\"tabela\":\"contas\","
                + "\"instrucao\":\"Saldo nao pode ficar negativo.\",},\n"
                + "  {\"titulo\":\"CPF unico\",\"descricao\":\"Sem CPF duplicado.\"}\n]}";

            var variants = RuleGeneratorService.ParseRules(variant);

            if (variants.Count != 2 || variants[1].Prompt != "Sem CPF duplicado.")
                throw new InvalidOperationException("Variacoes de JSON nao interpretadas: " + variants.Count);
        });

        Step("Ler a pasta do projeto com o scanner de codigo-fonte", () =>
        {
            var scan = SourceCodeScanner.Scan(ProjectFolder(),
                new SourceScanOptions { MaxFiles = 80, MaxTotalChars = 200_000 });

            if (scan.Files.Count == 0)
                throw new InvalidOperationException("Nenhum arquivo lido.");

            if (scan.Digest.Length < 200)
                throw new InvalidOperationException("Resumo do codigo muito curto.");

            // Garante que o scanner desce nas subpastas do projeto.
            if (!scan.Files.Any(f => f.RelativePath.Contains(Path.DirectorySeparatorChar)
                                     || f.RelativePath.Contains(Path.AltDirectorySeparatorChar)))
            {
                throw new InvalidOperationException("O scanner nao leu arquivos das subpastas.");
            }

            AppServices.Current.LastScan = scan;
        });

        Step("Registrar execucao de analise", () =>
        {
            AppServices.Current.Runs.Insert(new AnalysisRun
            {
                ConnectionName = "Teste MySQL",
                ProviderName = "Diagnostico",
                Model = "selftest",
                Question = "teste",
                Success = false,
                ErrorMessage = "execucao de teste",
                CreatedUtc = DateTime.UtcNow
            });

            if (AppServices.Current.Runs.GetRecent(1).Count != 1)
                throw new InvalidOperationException("Historico nao registrado.");
        });

        Step("Criar os clientes de IA (API e CLI)", () =>
        {
            foreach (AiProviderKind kind in AiProviderInfo.All)
            {
                var config = AppServices.Current.Providers.GetByKind(kind)
                             ?? throw new InvalidOperationException("Provedor ausente: " + kind);

                _ = AiClientFactory.Create(config);

                var cli = new AiProviderConfig { Id = config.Id, Kind = kind, Mode = AiInvocationMode.Cli };
                _ = AiClientFactory.Create(cli);
            }
        });

        Step("Montar prompts de analise", () =>
        {
            var rules = AppServices.Current.Rules.GetByConnection(connectionId);
            var questions = AppServices.Current.Questions.GetByConnection(connectionId);
            var system = AiPromptBuilder.BuildSystemPrompt(rules);
            var user = AiPromptBuilder.BuildUserPrompt("analise geral", FakeSchema(), new List<SampleBlock>(),
                null, questions);

            if (system.Length < 200 || user.Length < 200)
                throw new InvalidOperationException("Prompts muito curtos.");

            // Separacao NoSQL x relacional: no NoSQL o digest e os prompts nao podem
            // usar vocabulario relacional (TABELA) nem pedir SQL.
            var noSqlSchema = FakeSchema();
            noSqlSchema.Kind = DatabaseKind.MongoDb;

            foreach (var table in noSqlSchema.Tables)
                table.ObjectType = "colecao";

            var noSqlDigest = noSqlSchema.ToPromptDigest(int.MaxValue);

            if (!noSqlDigest.Contains("COLECAO") || noSqlDigest.Contains("TABELA"))
                throw new InvalidOperationException("Digest NoSQL com vocabulario relacional.");

            if (!AiPromptBuilder.BuildNoSqlUserPrompt("quantos documentos?", noSqlSchema, new List<SampleBlock>())
                    .Contains("ESTRUTURA DO BANCO NOSQL"))
                throw new InvalidOperationException("Prompt NoSQL sem a estrutura NoSQL.");

            if (AiPromptBuilder.BuildNoSqlSystemPrompt(rules).Contains("SELECT"))
                throw new InvalidOperationException("Prompt NoSQL pedindo SQL.");
        });

        Step("Exportar arquivo de estrutura", () =>
        {
            var path = Path.Combine(AppPaths.ExportFolder, "selftest-estrutura.txt");
            File.WriteAllText(path, FakeSchema().ToPromptDigest(int.MaxValue));

            if (new FileInfo(path).Length < 100)
                throw new InvalidOperationException("Arquivo exportado vazio.");
        });

        Step("Gerar o PDF do relatorio (cabecalho e tabela de dados)", () =>
        {
            var question = new AnalysisQuestion
            {
                Name = "Resumo geral",
                Text = "Quantos lancamentos existem por situacao?",
                Answer = "Existem **tres** situacoes distintas nos lancamentos.",
                SqlGenerated = "SELECT situacao, COUNT(*) FROM lancamentos GROUP BY situacao"
            };

            var connection = new ConnectionProfile
            {
                Name = "conexao-teste",
                Kind = DatabaseKind.PostgreSql,
                Host = "localhost",
                Databases = new List<string> { "askmybase" },
                SchemaSummary = "# Visao geral\n\nBanco de teste com as tabelas principais.",
                SchemaSummaryUtc = DateTime.UtcNow
            };

            var data = new QueryResult
            {
                Ok = true,
                Columns = new[] { "situacao", "total" },
                Rows = new List<string?[]>
                {
                    new string?[] { "aberto", "12" },
                    new string?[] { "pago", "98" },
                    new string?[] { null, "1" }
                }
            };

            Directory.CreateDirectory(AppPaths.ExportFolder);

            // Sem logo: o cabecalho imprime apenas o nome.
            var semLogo = Path.Combine(AppPaths.ExportFolder, "selftest-relatorio.pdf");
            new ReportPdfService(new CompanyInfo { Name = "Empresa de Teste" }).Build(question, connection, semLogo, data);

            if (new FileInfo(semLogo).Length < 1000)
                throw new InvalidOperationException("PDF sem logo muito pequeno.");

            // Com logo: cabecalho com imagem e a tabela na sequencia.
            var logoPath = Path.Combine(AppPaths.Root, "selftest-logo.png");

            using (var bitmap = new System.Drawing.Bitmap(160, 48))
            using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
            {
                graphics.Clear(System.Drawing.Color.SteelBlue);
                bitmap.Save(logoPath, System.Drawing.Imaging.ImageFormat.Png);
            }

            var comLogo = Path.Combine(AppPaths.ExportFolder, "selftest-relatorio-logo.pdf");
            new ReportPdfService(new CompanyInfo { Name = "Empresa de Teste", LogoPath = logoPath })
                .Build(question, connection, comLogo, data);

            if (new FileInfo(comLogo).Length < 1000)
                throw new InvalidOperationException("PDF com logo muito pequeno.");

            // PDF do resumo da estrutura (tela Estrutura).
            var estruturaPdf = Path.Combine(AppPaths.ExportFolder, "selftest-estrutura.pdf");
            new ReportPdfService(new CompanyInfo { Name = "Empresa de Teste" }).BuildSchema(connection, estruturaPdf);

            if (new FileInfo(estruturaPdf).Length < 1000)
                throw new InvalidOperationException("PDF da estrutura muito pequeno.");
        });

        Step("Conectar a um banco SQLite (arquivo local)", () =>
        {
            // Cria um banco SQLite temporario para exercitar o conector de arquivo.
            var path = Path.Combine(AppPaths.Root, "selftest-sqlite.db");
            if (File.Exists(path))
                File.Delete(path);

            using (var connection = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={path}"))
            {
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = """
                    CREATE TABLE clientes (id INTEGER PRIMARY KEY, nome TEXT NOT NULL);
                    CREATE TABLE lancamentos (
                        id INTEGER PRIMARY KEY,
                        cliente_id INTEGER NOT NULL,
                        situacao TEXT,
                        valor REAL,
                        FOREIGN KEY (cliente_id) REFERENCES clientes(id));
                    INSERT INTO clientes (nome) VALUES ('Ana'), ('Bruno'), ('Carla');
                    INSERT INTO lancamentos (cliente_id, situacao, valor)
                        VALUES (1, 'aberto', 10.5), (1, 'pago', 20.0), (2, 'aberto', 5.25);
                    """;
                command.ExecuteNonQuery();
            }

            var connector = AppServices.Current.Connectors.For(DatabaseKind.Sqlite);
            var profile = new ConnectionProfile
            {
                Name = "SQLite de teste",
                Kind = DatabaseKind.Sqlite,
                Host = path
            };

            var test = connector.TestAsync(profile).GetAwaiter().GetResult();
            if (!test.Ok)
                throw new InvalidOperationException("Teste de conexao SQLite falhou: " + test.Message);

            var schema = connector.ReadSchemaAsync(profile).GetAwaiter().GetResult();
            if (schema.Tables.Count != 2)
                throw new InvalidOperationException($"Esquema SQLite inesperado: {schema.Tables.Count} tabela(s).");

            var clientes = schema.Tables.FirstOrDefault(t => t.Name == "clientes")
                           ?? throw new InvalidOperationException("Tabela 'clientes' ausente no esquema SQLite.");

            if (!clientes.Columns.Any(c => c.Name == "id" && c.IsPrimaryKey))
                throw new InvalidOperationException("Chave primaria de 'clientes' nao reconhecida.");

            var result = connector.RunQueryAsync(profile, "SELECT COUNT(*) AS total FROM lancamentos", 100)
                .GetAwaiter().GetResult();

            if (!result.Ok || result.Rows.Count != 1 || result.Rows[0][0] != "3")
                throw new InvalidOperationException("Consulta SQLite retornou resultado inesperado.");
        });

        Step("Traduzir erro de SQLite (arquivo invalido e senha errada)", () =>
        {
            // Um arquivo de texto qualquer provoca o erro 26 (NOTADB) do SQLite.
            var path = Path.Combine(AppPaths.Root, "selftest-sqlite-invalido.txt");
            File.WriteAllText(path, "isto nao e um banco de dados");

            var connector = AppServices.Current.Connectors.For(DatabaseKind.Sqlite);

            // Sem senha: a leitura da estrutura deve falhar com mensagem traduzida.
            var semSenha = string.Empty;
            try
            {
                connector.ReadSchemaAsync(new ConnectionProfile
                {
                    Kind = DatabaseKind.Sqlite,
                    Host = path
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                semSenha = ex.Message;
            }

            if (semSenha.Length == 0)
                throw new InvalidOperationException("Arquivo invalido foi aceito como banco SQLite.");

            if (semSenha.Contains("file is not a database", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Erro do SQLite nao foi traduzido: " + semSenha);

            // Com senha: o teste de conexao deve indicar senha incorreta.
            var comSenha = connector.TestAsync(new ConnectionProfile
            {
                Kind = DatabaseKind.Sqlite,
                Host = path,
                Password = "senha-errada"
            }).GetAwaiter().GetResult();

            if (comSenha.Ok || !comSenha.Message.Contains("senha", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Mensagem de senha incorreta ausente: " + comSenha.Message);
        });

        report.Add("");
        report.Add(failures == 0
            ? "RESULTADO: todas as verificacoes passaram."
            : $"RESULTADO: {failures} verificacao(oes) falharam.");

        var text = string.Join(Environment.NewLine, report);

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
            File.WriteAllText(reportPath, text, Encoding.UTF8);
        }
        catch
        {
            // Relatorio em arquivo e opcional.
        }

        Console.WriteLine(text);

        return failures == 0 ? 0 : 1;
    }

    private static DatabaseSchema FakeSchema() => new()
    {
        Database = "demo",
        Kind = DatabaseKind.MySql,
        Tables = new List<SchemaTableInfo>
        {
            new()
            {
                Name = "clientes",
                SchemaName = "demo",
                ObjectType = "tabela",
                RowCount = 1520,
                Columns = new List<SchemaColumnInfo>
                {
                    new() { Name = "id", DataType = "int", IsNullable = false, IsPrimaryKey = true },
                    new() { Name = "nome", DataType = "varchar", MaxLength = 120, IsNullable = false },
                    new() { Name = "cpf", DataType = "varchar", MaxLength = 14 },
                    new() { Name = "email", DataType = "varchar", MaxLength = 160 },
                    new() { Name = "criado_em", DataType = "datetime", IsNullable = false }
                }
            },
            new()
            {
                Name = "lancamentos",
                SchemaName = "demo",
                ObjectType = "tabela",
                RowCount = 98000,
                Columns = new List<SchemaColumnInfo>
                {
                    new() { Name = "id", DataType = "int", IsNullable = false, IsPrimaryKey = true },
                    new() { Name = "cliente_id", DataType = "int", IsNullable = false },
                    new() { Name = "situacao", DataType = "varchar", MaxLength = 20 },
                    new() { Name = "valor", DataType = "decimal", MaxLength = 18 },
                    new() { Name = "data_vencimento", DataType = "date", IsNullable = false }
                }
            },
            new()
            {
                Name = "visao_mensal",
                SchemaName = "demo",
                ObjectType = "view",
                Columns = new List<SchemaColumnInfo>
                {
                    new() { Name = "mes", DataType = "varchar", MaxLength = 7 },
                    new() { Name = "total", DataType = "decimal", MaxLength = 18 }
                }
            }
        }
    };

    /// <summary>Sobe a arvore de diretorios ate encontrar o .csproj do projeto.</summary>
    private static string ProjectFolder()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (directory.GetFiles("*.csproj").Length > 0)
                return directory.FullName;

            directory = directory.Parent;
        }

        return AppContext.BaseDirectory;
    }
}
