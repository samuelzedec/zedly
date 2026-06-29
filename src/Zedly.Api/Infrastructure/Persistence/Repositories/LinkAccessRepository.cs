using Zedly.Api.Infrastructure.Persistence.Models;
using Zedly.Api.Shared.Repositories;

namespace Zedly.Api.Infrastructure.Persistence.Repositories;

internal sealed class LinkAccessRepository(AppDbContext context)
    : Repository<LinkAccesses>(context), ILinkAccessRepository;
