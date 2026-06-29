namespace Zedly.Api.Shared.Services;

/// <summary>
/// Interface que define uma funcionalidade para incrementar um contador de forma assíncrona.
/// </summary>
public interface IShortcodeCounterService
{
    /// <summary>
    /// Incrementa o contador de forma assíncrona e retorna o novo valor atualizado.
    /// </summary>
    /// <returns>O novo valor do contador após o incremento.</returns>
    Task<long> IncrementAsync();
}