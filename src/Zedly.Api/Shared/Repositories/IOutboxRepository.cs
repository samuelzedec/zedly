using Zedly.Api.Infrastructure.Persistence.Models;

namespace Zedly.Api.Shared.Repositories;

public interface IOutboxRepository : IRepository<OutboxMessages>
{
    /// <summary>
    /// Obtém uma mensagem de saída pelo seu identificador de forma assíncrona.
    /// </summary>
    /// <param name="id">O identificador único da mensagem de saída a ser obtida.</param>
    /// <param name="cancellationToken">Um token para monitorar solicitações de cancelamento da operação.</param>
    /// <returns>Uma tarefa que retorna a mensagem de saída correspondente ao identificador ou nulo se não encontrada.</returns>
    Task<OutboxMessages?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
