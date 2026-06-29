using Zedly.Api.Shared.Abstractions.Queries;
using Zedly.Api.Shared.Messages;

namespace Zedly.Api.Features.Links.Redirect;

internal sealed record RedirectQuery(ClickTrackingMessage ClickTrackingMessage)
    : IQuery<RedirectResponse>;