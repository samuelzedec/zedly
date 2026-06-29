using Zedly.Api.Shared.Results;
using ApiResult = Microsoft.AspNetCore.Http.Results;

namespace Zedly.Api.Shared.Extensions;

public static class ResultExtensions
{
    extension(Result result)
    {
        public IResult ToActionResult() => result.IsSuccess
            ? ApiResult.NoContent()
            : ApiResult.Json(
                data: result.Error,
                statusCode: (int)result.Error!.Type
            );
    }

    extension<T>(Result<T> result) where T : class
    {
        public IResult ToActionResult(string? locationUri = null)
        {
            if (result.IsSuccess && locationUri is not null)
                return ApiResult.Created(locationUri, result.Value);

            if (result.IsSuccess)
                return ApiResult.Ok(result.Value);

            return ApiResult.Json(
                data: result.Error,
                statusCode: (int)result.Error!.Type
            );
        }
    }
}