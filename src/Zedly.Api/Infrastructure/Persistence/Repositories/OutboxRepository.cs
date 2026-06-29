using Microsoft.EntityFrameworkCore;
using Zedly.Api.Infrastructure.Persistence.Models;
using Zedly.Api.Shared.Repositories;

namespace Zedly.Api.Infrastructure.Persistence.Repositories;

internal sealed class OutboxRepository(AppDbContext context)
    : Repository<OutboxMessages>(context), IOutboxRepository
{
    public async Task<OutboxMessages?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _table.FirstOrDefaultAsync(om => om.Id == id, cancellationToken);
}