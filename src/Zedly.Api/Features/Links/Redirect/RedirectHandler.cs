using System.Text.Json;
using Zedly.Api.Infrastructure.Persistence.Models;
using Zedly.Api.Shared.Abstractions.Queries;
using Zedly.Api.Shared.Channels;
using Zedly.Api.Shared.Constants;
using Zedly.Api.Shared.Messages;
using Zedly.Api.Shared.Repositories;
using Zedly.Api.Shared.Results;
using Zedly.Api.Shared.Services;

namespace Zedly.Api.Features.Links.Redirect;

internal sealed class RedirectHandler(
    ILinkRepository repository,
    IOutboxRepository outboxRepository,
    ICacheService cacheService,
    IClickTrackingChannel clickTrackingChannel)
    : IQueryHandler<RedirectQuery, RedirectResponse>
{
    public async ValueTask<Result<RedirectResponse>> Handle(
        RedirectQuery query,
        CancellationToken cancellationToken)
    {
        var shortcode = query.ClickTrackingMessage.Shortcode;
        var cacheKey = $"{CacheKeyConstants.LinkShortcode}{shortcode}";

        var url = await cacheService.GetAsync<string>(cacheKey);
        if (!string.IsNullOrEmpty(url))
        {
            await EnqueueClickTrackingAsync(
                query.ClickTrackingMessage with { ClickedUrl = url },
                cancellationToken);

            return new RedirectResponse(url);
        }

        var link = await repository.GetByShortcodeAsync(shortcode, cancellationToken);
        if (link is null) return Error.NotFound("Shortcode não encontrado.");

        await cacheService.SetAsync(cacheKey, link.OriginalUrl);

        await EnqueueClickTrackingAsync(
            query.ClickTrackingMessage with { ClickedUrl = link.OriginalUrl },
            cancellationToken);

        return new RedirectResponse(link.OriginalUrl);
    }

    private async Task EnqueueClickTrackingAsync(ClickTrackingMessage message, CancellationToken cancellationToken)
    {
        var outboxMessage = new OutboxMessages
        {
            Type = nameof(ClickTrackingMessage), Payload = JsonSerializer.Serialize(message)
        };

        await outboxRepository.CreateAsync(outboxMessage, cancellationToken);
        await outboxRepository.SaveChangesAsync(cancellationToken);

        await clickTrackingChannel.Writer.WriteAsync(outboxMessage.Id, cancellationToken);
    }
}