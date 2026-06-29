namespace Zedly.Api.Shared.Services;

/// <summary>
/// Interface que define as operações básicas para interação com um sistema de cache.
/// Permite armazenar, recuperar e remover valores associados a chaves específicas.
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Define de forma assíncrona um valor no cache associado a uma chave específica,
    /// com uma opção de duração de tempo para expiração (TTL).
    /// </summary>
    /// <typeparam name="T">O tipo do valor a ser armazenado no cache.</typeparam>
    /// <param name="key">A chave única utilizada para identificar o valor no cache.</param>
    /// <param name="value">O valor a ser armazenado no cache.</param>
    /// <param name="ttl">O intervalo de tempo opcional após o qual o valor no cache expirará.</param>
    /// <returns>Uma tarefa que representa a operação assíncrona de armazenamento no cache.</returns>
    Task SetAsync<T>(string key, T value, TimeSpan? ttl = null);

    /// <summary>
    /// Recupera de forma assíncrona um valor armazenado no cache associado a uma chave específica.
    /// </summary>
    /// <typeparam name="T">O tipo do valor armazenado no cache.</typeparam>
    /// <param name="key">A chave única utilizada para identificar o valor no cache.</param>
    /// <returns>Uma tarefa que representa a operação assíncrona de recuperação no cache. O resultado contém o valor recuperado ou null se a chave não for encontrada.</returns>
    Task<T?> GetAsync<T>(string key);

    /// <summary>
    /// Remove de forma assíncrona um item armazenado no cache associado a uma chave específica.
    /// </summary>
    /// <param name="key">A chave única utilizada para identificar o item no cache a ser removido.</param>
    /// <returns>Uma tarefa que representa a operação assíncrona de remoção no cache.</returns>
    Task RemoveAsync(string key);
}