using Payroll.SharedKernel.Results;

namespace Payroll.Api;

internal static class ResultExtensions
{
    public static IResult ToProblemResult(this Result result, HttpContext httpContext)
    {
        var (statusCode, title) = result.Error.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation error"),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Resource not found"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Resource conflict"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected failure")
        };

        return Results.Problem(
            statusCode: statusCode,
            title: title,
            detail: result.Error.Description,
            instance: httpContext.Request.Path,
            extensions: new Dictionary<string, object?>
            {
                ["errorCode"] = result.Error.Code
            });
    }
}
