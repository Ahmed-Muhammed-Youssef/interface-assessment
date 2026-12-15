using Microsoft.AspNetCore.Mvc;
using Payroll.Application.Employees;
using Payroll.Application.Employees.CreateEmployee;
using Payroll.Application.Employees.DeleteEmployee;
using Payroll.Application.Employees.GetEmployeeById;
using Payroll.Application.Employees.ListEmployees;
using Payroll.Application.Employees.UpdateEmployee;
using Payroll.Domain.Employees.Enums;

namespace Payroll.Api.Employees;

public static class EmployeeEndpoints
{
    private const string ClientTimeZoneHeader = "X-Time-Zone";

    public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/employees")
            .WithTags("Employees");

        group.MapPost("/", CreateEmployeeAsync)
            .WithName("CreateEmployee")
            .WithSummary("Create a new employee")
            .Produces<EmployeeResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapGet("/", ListEmployeesAsync)
            .WithName("ListEmployees")
            .WithSummary("List employees with pagination and optional filtering")
            .Produces<PagedResponse<EmployeeResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", GetEmployeeByIdAsync)
            .WithName("GetEmployeeById")
            .WithSummary("Get an employee by ID")
            .Produces<EmployeeResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut("/{id:guid}", UpdateEmployeeAsync)
            .WithName("UpdateEmployee")
            .WithSummary("Update an employee")
            .Produces<EmployeeResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:guid}", DeleteEmployeeAsync)
            .WithName("DeleteEmployee")
            .WithSummary("Soft-delete an employee")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> CreateEmployeeAsync(
        [FromBody] CreateEmployeeRequest request,
        CreateEmployeeHandler handler,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var clientTimeZone = httpContext.Request.Headers[ClientTimeZoneHeader].FirstOrDefault();

        var command = new CreateEmployeeCommand(
            request.FullName,
            request.Email,
            request.JobTitle,
            request.Department,
            request.HireDate,
            request.BaseMonthlySalary,
            request.Status,
            clientTimeZone,
            request.Allowances,
            request.Deductions);

        var result = await handler.HandleAsync(command, cancellationToken);

        return result.IsSuccess
            ? TypedResults.Created($"/api/employees/{result.Value.Id}", result.Value)
            : result.ToProblemResult(httpContext);
    }

    private static async Task<IResult> ListEmployeesAsync(
        ListEmployeesHandler handler,
        HttpContext httpContext,
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] EmployeeStatus? status = null,
        [FromQuery] string? department = null)
    {
        var query = new ListEmployeesQuery(page, pageSize, search, status, department);
        var result = await handler.HandleAsync(query, cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.ToProblemResult(httpContext);
    }

    private static async Task<IResult> GetEmployeeByIdAsync(
        Guid id,
        GetEmployeeByIdHandler handler,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetEmployeeByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.ToProblemResult(httpContext);
    }

    private static async Task<IResult> UpdateEmployeeAsync(
        Guid id,
        [FromBody] UpdateEmployeeRequest request,
        UpdateEmployeeHandler handler,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var clientTimeZone = httpContext.Request.Headers[ClientTimeZoneHeader].FirstOrDefault();

        var command = new UpdateEmployeeCommand(
            id,
            request.FullName,
            request.Email,
            request.JobTitle,
            request.Department,
            request.HireDate,
            request.BaseMonthlySalary,
            request.Status,
            clientTimeZone,
            request.Allowances,
            request.Deductions);

        var result = await handler.HandleAsync(command, cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.ToProblemResult(httpContext);
    }

    private static async Task<IResult> DeleteEmployeeAsync(
        Guid id,
        DeleteEmployeeHandler handler,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new DeleteEmployeeCommand(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.NoContent()
            : result.ToProblemResult(httpContext);
    }
}
