namespace Zedly.Api.Shared.Services;

/// <summary>
/// Interface responsável por serviços de codificação e decodificação de valores usando algoritmos de hash.
/// </summary>
public interface IHashService
{
    /// <summary>
    /// Codifica um valor numérico em um formato de hash.
    /// </summary>
    /// <param name="value">O valor numérico que será codificado.</param>
    /// <returns>O valor codificado como uma string de hash.</returns>
    string Encode(long value);

    /// <summary>
    /// Decodifica uma string de hash em seu valor numérico original.
    /// </summary>
    /// <param name="value">A string de hash que será decodificada.</param>
    /// <returns>O valor numérico original resultante da decodificação.</returns>
    long Decode(string value);
}