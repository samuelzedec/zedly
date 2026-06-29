using Mediator;
using ZedEndpoints.Abstractions;
using ZedEndpoints.Attributes;
using Zedly.Api.Shared.Extensions;
using Zedly.Api.Shared.Messages;
using Zedly.Api.Shared.Results;

namespace Zedly.Api.Features.Links.Redirect;

[NoGlobalPrefix]
file sealed class RedirectEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
        => app.MapGet("/{shortcode}", HandleAsync)
            .WithName("Redirect")
            .WithTags("Links")
            .WithSummary("Redireciona para a URL original associada ao shortcode.")
            .WithDescription(
                """
                Recebe um shortcode via rota e redireciona o cliente para a URL original cadastrada no sistema.

                **Parâmetros:**
                - `shortcode` (obrigatório): Código curto que identifica o link. Informado diretamente na URL.

                **Regras de negócio:**
                - O shortcode é resolvido via cache; se ausente, consulta o banco de dados e armazena o resultado.
                - Caso o shortcode não exista, retorna `404 Not Found`.
                - Caso exista, realiza um redirecionamento `302 Found` para a URL original cadastrada.
                """)
            .Produces(StatusCodes.Status302Found)
            .Produces<Error>(StatusCodes.Status404NotFound)
            .Produces<Error>(StatusCodes.Status500InternalServerError);

    private static async Task<IResult> HandleAsync(
        string shortcode,
        HttpContext httpContext,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var query = new RedirectQuery(CreateFromHttpContext(httpContext, shortcode));
        var result = await mediator.Send(query, cancellationToken);
        return result.IsSuccess ? Results.Redirect(result.Value!.OriginalUrl) : result.ToActionResult();
    }

    private static ClickTrackingMessage CreateFromHttpContext(HttpContext context, string shortcode)
    {
        var headers = context.Request.Headers;
        return new ClickTrackingMessage(
            Shortcode: shortcode,
            IpAddress: context.Connection.RemoteIpAddress?.ToString(),
            UserAgent: headers.UserAgent.ToString(),
            Referrer: headers.Referer.ToString(),
            ClickedAt: DateTimeOffset.UtcNow,
            ClickedUrl: string.Empty
        );
    }
}