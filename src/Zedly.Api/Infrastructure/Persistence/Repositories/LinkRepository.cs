using Microsoft.EntityFrameworkCore;
using Zedly.Api.Infrastructure.Persistence.Models;
using Zedly.Api.Shared.Repositories;

namespace Zedly.Api.Infrastructure.Persistence.Repositories;

internal sealed class LinkRepository(AppDbContext context)
    : Repository<Link>(context), ILinkRepository
{
    public Task<Link?> GetByShortcodeAsync(
        string shortcode,
        CancellationToken cancellationToken = default)
    {
        return _table
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Shortcode == shortcode, cancellationToken);
    }
}