using Zedly.Api.Infrastructure.Persistence.Models;

namespace Zedly.Api.Shared.Repositories;

public interface ILinkRepository : IRepository<Link>
{
    /// <summary>
    /// Obtém uma entidade de Link a partir de seu shortcode de forma assíncrona.
    /// </summary>
    /// <param name="shortcode">O shortcode associado ao Link a ser recuperado.</param>
    /// <param name="cancellationToken">Um token para monitorar solicitações de cancelamento da operação.</param>
    /// <returns>Uma tarefa que representa a operação de busca, contendo a entidade Link ou null caso não seja encontrada.</returns>
    Task<Link?> GetByShortcodeAsync(string shortcode, CancellationToken cancellationToken = default);
}