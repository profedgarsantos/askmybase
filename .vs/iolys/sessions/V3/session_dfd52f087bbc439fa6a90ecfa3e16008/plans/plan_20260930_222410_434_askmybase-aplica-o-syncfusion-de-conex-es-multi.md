# AskMyBase - aplicação Syncfusion de conexões multi-banco com análise por IA

Status: active
Updated: 2026-09-30 22:24:10

## Tasks

- [ ] Atualizar AskMyBase.csproj com Syncfusion 35.1.37 + drivers (MySqlConnector, Npgsql, SqlClient, MongoDB, Firestore, SQLite/SQLCipher) e registrar a licença no Program.cs `in_progress`
- [ ] Núcleo: caminhos, cofre de senha mestra (PBKDF2), banco SQLite criptografado (SQLCipher) com schema e repositórios `pending`
- [ ] Modelos de domínio: conexões, provedores de IA, regras, catálogo de modelos, execuções de análise `pending`
- [ ] Conectores multi-banco (MySQL, Postgres, SQL Server, MongoDB, Firebase) com teste de conexão, leitura de estrutura e consulta `pending`
- [ ] Clientes de IA (Claude/Anthropic, ChatGPT/OpenAI, DeepSeek + modo CLI do Claude Code) e montagem de prompts `pending`
- [ ] Catálogo híbrido de modelos (estático + sincronização ao vivo OpenAI/Anthropic/DeepSeek/OpenRouter) `pending`
- [ ] Regras: geradas do schema, criadas pelo usuário e extraídas do código-fonte (scanner de pasta + IA) `pending`
- [ ] UI Syncfusion: tela de senha mestra, shell com ribbon, telas de Conexões, IAs/API keys, Regras, Código-fonte, Análise, Modelos e Sobre `pending`
- [ ] Remover Form1 legado, compilar, corrigir erros de API Syncfusion e validar a aplicação `pending`
