using Mediator;
using ZedEndpoints.Abstractions;
using Zedly.Api.Shared.Extensions;
using Zedly.Api.Shared.Results;

namespace Zedly.Api.Features.Links.CreateLink;

file sealed class CreateLinkEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapPost("/links", HandleAsync)
            .WithName("CreateLink")
            .WithTags("Links")
            .WithSummary("Encurta uma URL e retorna o shortcode gerado.")
            .WithDescription(
                """
                Gera um shortcode único para a URL informada e persiste o vínculo no banco de dados.

                **Parâmetros:**
                - `originalUrl` (obrigatório): URL absoluta a ser encurtada. Deve ser válida e ter no máximo 2048 caracteres.

                **Regras de negócio:**
                - A URL deve ser absoluta e bem formada; caso contrário, retorna `404 Bad Request`.
                - O shortcode é gerado a partir de um contador global codificado via hash, garantindo unicidade.
                """)
            .Produces<CreateLinkResponse>()
            .Produces<Error>(StatusCodes.Status400BadRequest)
            .Produces<Error>(StatusCodes.Status500InternalServerError);

    private static async Task<IResult> HandleAsync(
        CreateLinkCommand command,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }
}