using Zedly.Api.Infrastructure.Persistence.Models;
using Zedly.Api.Shared.Abstractions.Commands;
using Zedly.Api.Shared.Repositories;
using Zedly.Api.Shared.Results;
using Zedly.Api.Shared.Services;

namespace Zedly.Api.Features.Links.CreateLink;

internal sealed class CreateLinkHandler(
    IShortcodeCounterService shortcodeCounterService,
    IHashService hashService,
    ILinkRepository repository)
    : ICommandHandler<CreateLinkCommand, CreateLinkResponse>
{
    public async ValueTask<Result<CreateLinkResponse>> Handle(
        CreateLinkCommand command,
        CancellationToken cancellationToken)
    {
        var shortcode = hashService.Encode(await shortcodeCounterService.IncrementAsync());
        var link = new Link { OriginalUrl = command.OriginalUrl, Shortcode = shortcode };

        await repository.CreateAsync(link, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return new CreateLinkResponse(shortcode);
    }
}