using Zedly.Api.Shared.Abstractions.Commands;

namespace Zedly.Api.Features.Links.CreateLink;

internal sealed record CreateLinkCommand(string OriginalUrl)
    : ICommand<CreateLinkResponse>;