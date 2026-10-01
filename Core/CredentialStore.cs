using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace AskMyBase.Core;

/// <summary>
/// Guarda a chave do banco local para o recurso "lembrar a senha". O conteudo e
/// cifrado com a DPAPI do Windows no escopo do usuario atual: somente este usuario,
/// nesta maquina, consegue ler o arquivo. A senha em texto plano nunca e gravada.
/// </summary>
public static class CredentialStore
{
    private const int CryptProtectUiForbidden = 0x1;

    private static string RememberFile => Path.Combine(AppPaths.Root, "remember.dat");

    /// <summary>Existe uma senha lembrada neste computador?</summary>
    public static bool HasSaved => File.Exists(RememberFile);

    /// <summary>Guarda a chave do banco para desbloquear automaticamente nas proximas execucoes.</summary>
    public static void Save(string databaseKey)
    {
        if (string.IsNullOrWhiteSpace(databaseKey))
            throw new ArgumentException("Chave do banco vazia.", nameof(databaseKey));

        AppPaths.EnsureCreated();
        File.WriteAllBytes(RememberFile, Protect(Encoding.UTF8.GetBytes(databaseKey)));
        AppPaths.Log("Senha mestra lembrada neste computador.");
    }

    /// <summary>Remove a senha lembrada.</summary>
    public static void Clear()
    {
        try
        {
            if (File.Exists(RememberFile))
                File.Delete(RememberFile);
        }
        catch (Exception ex)
        {
            AppPaths.Log("Falha ao remover a senha lembrada: " + ex.Message);
        }
    }

    /// <summary>Tenta ler a chave lembrada. Devolve false quando nao ha nada salvo ou a leitura falha.</summary>
    public static bool TryLoad(out string databaseKey)
    {
        databaseKey = string.Empty;

        try
        {
            if (!File.Exists(RememberFile))
                return false;

            databaseKey = Encoding.UTF8.GetString(Unprotect(File.ReadAllBytes(RememberFile)));
            return !string.IsNullOrWhiteSpace(databaseKey);
        }
        catch (Exception ex)
        {
            AppPaths.Log("Falha ao ler a senha lembrada: " + ex.Message);
            Clear();
            return false;
        }
    }

    private static byte[] Protect(byte[] data)
    {
        var input = new DataBlob { cbData = data.Length, pbData = Marshal.AllocHGlobal(data.Length) };

        try
        {
            Marshal.Copy(data, 0, input.pbData, data.Length);

            if (!CryptProtectData(ref input, null, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero,
                    CryptProtectUiForbidden, out var output))
                throw new CryptographicException("CryptProtectData falhou: " + Marshal.GetLastWin32Error());

            try
            {
                return CopyFrom(output);
            }
            finally
            {
                if (output.pbData != IntPtr.Zero)
                    LocalFree(output.pbData);
            }
        }
        finally
        {
            Marshal.FreeHGlobal(input.pbData);
        }
    }

    private static byte[] Unprotect(byte[] data)
    {
        var input = new DataBlob { cbData = data.Length, pbData = Marshal.AllocHGlobal(data.Length) };

        try
        {
            Marshal.Copy(data, 0, input.pbData, data.Length);

            if (!CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero,
                    CryptProtectUiForbidden, out var output))
                throw new CryptographicException("CryptUnprotectData falhou: " + Marshal.GetLastWin32Error());

            try
            {
                return CopyFrom(output);
            }
            finally
            {
                if (output.pbData != IntPtr.Zero)
                    LocalFree(output.pbData);
            }
        }
        finally
        {
            Marshal.FreeHGlobal(input.pbData);
        }
    }

    private static byte[] CopyFrom(DataBlob blob)
    {
        var buffer = new byte[blob.cbData];
        Marshal.Copy(blob.pbData, buffer, 0, blob.cbData);
        return buffer;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DataBlob
    {
        public int cbData;
        public IntPtr pbData;
    }

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CryptProtectData(ref DataBlob pDataIn, string? szDataDescr,
        IntPtr pOptionalEntropy, IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, out DataBlob pDataOut);

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CryptUnprotectData(ref DataBlob pDataIn, IntPtr ppszDataDescr,
        IntPtr pOptionalEntropy, IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, out DataBlob pDataOut);

    [DllImport("kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr hMem);
}
