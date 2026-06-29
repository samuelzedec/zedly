using Microsoft.AspNetCore.Diagnostics;
using Zedly.Api.Shared.Results;

namespace Zedly.Api.Shared.Middlewares;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    private const string InternalServerErrorMessage
        = "Ocorreu um erro inesperado. Tente novamente mais tarde.";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Exception occurred: {ExceptionType} - {Message}",
            exception.GetType().Name, exception.Message);

        var error = Error.InternalServer(InternalServerErrorMessage);
        httpContext.Response.StatusCode = (int)error.Type;

        await httpContext.Response.WriteAsJsonAsync(error, cancellationToken);
        return true;
    }
}