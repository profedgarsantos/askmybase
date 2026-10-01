using Microsoft.Data.Sqlite;
using System.Security.Cryptography;
using System.Text.Json;

namespace AskMyBase.Core;

/// <summary>
/// Guarda o verificador da senha mestra e deriva a chave do banco SQLite (SQLCipher).
/// A senha em si nunca e gravada em disco.
/// </summary>
public static class MasterKeyStore
{
    private sealed class Record
    {
        public string Salt { get; set; } = string.Empty;
        public string DbSalt { get; set; } = string.Empty;
        public int Iterations { get; set; } = AppConstants.Pbkdf2Iterations;
        public string Verifier { get; set; } = string.Empty;
        public string CreatedUtc { get; set; } = string.Empty;
    }

    public static bool Exists => File.Exists(AppPaths.MasterFile);

    /// <summary>Cria o cofre pela primeira vez e devolve a chave do banco.</summary>
    public static string Create(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("A senha mestra nao pode ser vazia.", nameof(password));

        AppPaths.EnsureCreated();

        var (recordJson, databaseKey) = BuildRecord(password);
        WriteRecord(recordJson);

        AppPaths.Log("Cofre de senha mestra criado.");

        return databaseKey;
    }

    /// <summary>
    /// Troca a senha mestra: confere a senha atual, reencripta o banco SQLite
    /// (SQLCipher) com a nova chave e regrava o verificador. Devolve a nova chave.
    /// </summary>
    public static bool ChangePassword(string currentPassword, string newPassword,
        out string newDatabaseKey, out string error)
    {
        newDatabaseKey = string.Empty;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
        {
            error = "Use ao menos 8 caracteres na nova senha.";
            return false;
        }

        if (!TryUnlock(currentPassword, out var currentKey, out error))
            return false;

        string previousRecord;

        try
        {
            previousRecord = File.ReadAllText(AppPaths.MasterFile);
        }
        catch (Exception ex)
        {
            error = "Falha ao ler o cofre: " + ex.Message;
            return false;
        }

        var (recordJson, newKey) = BuildRecord(newPassword);

        try
        {
            Rekey(currentKey, newKey);
        }
        catch (Exception ex)
        {
            error = "Falha ao reencriptar o banco: " + ex.Message;
            return false;
        }

        try
        {
            WriteRecord(recordJson);
        }
        catch (Exception ex)
        {
            // Desfaz a troca para nao deixar o banco com uma chave sem verificador.
            try
            {
                Rekey(newKey, currentKey);
                File.WriteAllText(AppPaths.MasterFile, previousRecord);
            }
            catch
            {
                // Sem recuperacao possivel: o cofre original ja foi sobrescrito.
            }

            error = "Falha ao gravar o cofre: " + ex.Message;
            return false;
        }

        AppPaths.Log("Senha mestra alterada.");
        newDatabaseKey = newKey;
        return true;
    }

    /// <summary>Reencripta o banco SQLite trocando a chave antiga pela nova (PRAGMA rekey do SQLCipher).</summary>
    private static void Rekey(string fromKey, string toKey)
    {
        using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = AppPaths.DatabaseFile,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Password = fromKey,
            Pooling = false
        }.ToString());

        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA rekey = '" + toKey.Replace("'", "''") + "';";
        command.ExecuteNonQuery();
    }

    /// <summary>Valida a senha e devolve a chave do banco.</summary>
    public static bool TryUnlock(string password, out string databaseKey, out string error)
    {
        databaseKey = string.Empty;
        error = string.Empty;

        try
        {
            if (!File.Exists(AppPaths.MasterFile))
            {
                error = "Cofre de senha mestra nao encontrado.";
                return false;
            }

            var record = JsonSerializer.Deserialize<Record>(File.ReadAllText(AppPaths.MasterFile));
            if (record is null || string.IsNullOrEmpty(record.Salt) || string.IsNullOrEmpty(record.Verifier))
            {
                error = "Arquivo de senha mestra invalido.";
                return false;
            }

            var expected = Convert.FromBase64String(record.Verifier);
            var actual = Derive(password, Convert.FromBase64String(record.Salt), record.Iterations);

            if (!CryptographicOperations.FixedTimeEquals(expected, actual))
            {
                error = "Senha mestra incorreta.";
                return false;
            }

            databaseKey = DeriveHex(password, Convert.FromBase64String(record.DbSalt), record.Iterations);
            return true;
        }
        catch (Exception ex)
        {
            error = "Falha ao ler o cofre: " + ex.Message;
            return false;
        }
    }

    public static string DeriveHex(string password, byte[] salt, int iterations)
        => Convert.ToHexString(Derive(password, salt, iterations));

    /// <summary>Monta o cofre (verificador + chave do banco) para a senha, sem gravar em disco.</summary>
    private static (string RecordJson, string DatabaseKey) BuildRecord(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var dbSalt = RandomNumberGenerator.GetBytes(16);
        var iterations = AppConstants.Pbkdf2Iterations;

        var record = new Record
        {
            Salt = Convert.ToBase64String(salt),
            DbSalt = Convert.ToBase64String(dbSalt),
            Iterations = iterations,
            Verifier = Convert.ToBase64String(Derive(password, salt, iterations)),
            CreatedUtc = DateTime.UtcNow.ToString("o")
        };

        var json = JsonSerializer.Serialize(record, new JsonSerializerOptions { WriteIndented = true });

        return (json, DeriveHex(password, dbSalt, iterations));
    }

    private static void WriteRecord(string recordJson)
        => File.WriteAllText(AppPaths.MasterFile, recordJson);

    private static byte[] Derive(string password, byte[] salt, int iterations)
        => Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
}
