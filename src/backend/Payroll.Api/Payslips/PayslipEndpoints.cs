using Microsoft.AspNetCore.Mvc;
using Payroll.Application.Payslips;
using Payroll.Application.Payslips.GeneratePayslip;

namespace Payroll.Api.Payslips;

public static class PayslipEndpoints
{
    public static IEndpointRouteBuilder MapPayslipEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/employees/{id:guid}/payslip", GetEmployeePayslipAsync)
            .WithName("GetEmployeePayslip")
            .WithSummary("Calculate and return an employee payslip for a given YYYY-MM month")
            .WithTags("Payslips")
            .Produces<PayslipResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> GetEmployeePayslipAsync(
        Guid id,
        GeneratePayslipHandler handler,
        HttpContext httpContext,
        CancellationToken cancellationToken,
        [FromQuery] string? month = null)
    {
        var result = await handler.HandleAsync(new GeneratePayslipQuery(id, month), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.ToProblemResult(httpContext);
    }
}
