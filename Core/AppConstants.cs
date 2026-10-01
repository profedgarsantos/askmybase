namespace AskMyBase.Core;

/// <summary>Constantes globais da aplicacao.</summary>
public static class AppConstants
{
    public const string AppName = "AskMyBase";
    public const string Version = "1.0.0";

    /// <summary>Iteracoes do PBKDF2 usadas para a senha mestra.</summary>
    public const int Pbkdf2Iterations = 200_000;
}
