namespace Zedly.Api.Shared.Repositories;

public interface IRepository<TEntity> where TEntity : class
{
    /// <summary>
    /// Cria uma nova entidade no repositório de forma assíncrona.
    /// </summary>
    /// <param name="entity">A entidade a ser criada no repositório.</param>
    /// <param name="cancellationToken">Um token para monitorar solicitações de cancelamento da operação.</param>
    /// <returns>Uma tarefa que representa a operação de criação da entidade.</returns>
    Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atualiza uma entidade existente no repositório.
    /// </summary>
    /// <param name="entity">A entidade a ser atualizada no repositório.</param>
    void Update(TEntity entity);

    /// <summary>
    /// Remove uma entidade do repositório.
    /// </summary>
    /// <param name="entity">A entidade a ser removida do repositório.</param>
    void Delete(TEntity entity);

    /// <summary>
    /// Salva as alterações pendentes no repositório de forma assíncrona.
    /// </summary>
    /// <param name="cancellationToken">Um token para monitorar solicitações de cancelamento da operação.</param>
    /// <returns>Uma tarefa que representa a operação de salvamento das alterações.</returns>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}