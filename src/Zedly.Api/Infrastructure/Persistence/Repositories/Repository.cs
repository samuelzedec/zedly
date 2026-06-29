using Microsoft.EntityFrameworkCore;
using Zedly.Api.Shared.Repositories;

namespace Zedly.Api.Infrastructure.Persistence.Repositories;

internal abstract class Repository<T>(AppDbContext context) : IRepository<T>
    where T : class
{
    protected readonly DbSet<T> _table = context.Set<T>();

    public async Task CreateAsync(T entity, CancellationToken cancellationToken = default)
        => await _table.AddAsync(entity, cancellationToken);

    public void Update(T entity)
        => _table.Update(entity);

    public void Delete(T entity)
        => _table.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}