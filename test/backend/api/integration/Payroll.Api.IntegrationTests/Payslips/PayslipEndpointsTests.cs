using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Payroll.Api.Employees;
using Payroll.Api.IntegrationTests.Employees;
using Payroll.Application.Employees;
using Payroll.Application.Payslips;
using Payroll.Domain.Employees.Enums;

namespace Payroll.Api.IntegrationTests.Payslips;

public class PayslipEndpointsTests(PayrollApiWebApplicationFactory factory)
    : IClassFixture<PayrollApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task GetEmployeePayslip_WithAllowancesDeductionsUpdatesAndEdgeCases_WorksEndToEnd()
    {
        var client = factory.CreateClient();

        // 1. Create active employee with allowances & deductions
        var createRequest = new CreateEmployeeRequest(
            "Omar Hassan",
            "omar.hassan@company.com",
            "Staff Engineer",
            "Engineering",
            new DateOnly(2026, 2, 10),
            6000m,
            EmployeeStatus.Active,
            Allowances:
            [
                new PayComponentDto("Transport", 300m),
                new PayComponentDto("Housing", 700m)
            ],
            Deductions:
            [
                new PayComponentDto("Health Plan", 150m)
            ]);

        var createRes = await client.PostAsJsonAsync("/api/employees", createRequest, JsonOptions);
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);
        var employee = await createRes.Content.ReadFromJsonAsync<EmployeeResponse>(JsonOptions);
        Assert.NotNull(employee);
        Assert.Equal(2, employee.Allowances.Count);
        Assert.Single(employee.Deductions);

        // 2. GET /api/employees/{id}/payslip?month=2026-03
        // Gross = 6000 + 1000 = 7000; Tax = 0 + 300 + 400 = 700; Insurance = min(480, 400) = 400; Deductions = 150 -> Net = 5750
        var payslipRes = await client.GetAsync($"/api/employees/{employee.Id}/payslip?month=2026-03");
        Assert.Equal(HttpStatusCode.OK, payslipRes.StatusCode);

        var payslip = await payslipRes.Content.ReadFromJsonAsync<PayslipResponse>(JsonOptions);
        Assert.NotNull(payslip);
        Assert.Equal("2026-03", payslip.Month);
        Assert.Equal(6000m, payslip.BaseMonthlySalary);
        Assert.Equal(1000m, payslip.TotalAllowances);
        Assert.Equal(7000m, payslip.GrossSalary);
        Assert.Equal(700m, payslip.IncomeTax);
        Assert.Equal(400m, payslip.SocialInsurance);
        Assert.Equal(150m, payslip.TotalOtherDeductions);
        Assert.Equal(5750m, payslip.NetSalary);

        // 3. Update employee allowances & deductions (verifies EF Core child collection replacement)
        var updateRequest = new UpdateEmployeeRequest(
            employee.FullName,
            employee.Email,
            employee.JobTitle,
            employee.Department,
            employee.HireDate,
            5000m,
            EmployeeStatus.Active,
            Allowances: [],
            Deductions: [new PayComponentDto("Parking", 50m)]);

        var updateRes = await client.PutAsJsonAsync($"/api/employees/{employee.Id}", updateRequest, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, updateRes.StatusCode);

        // Gross = 5000 (boundary!); Tax = 300; Insurance = min(5000 * 0.08 = 400, 400) = 400; Deductions = 50 -> Net = 4250
        var updatedPayslip = await client.GetFromJsonAsync<PayslipResponse>(
            $"/api/employees/{employee.Id}/payslip?month=2026-03",
            JsonOptions);
        Assert.NotNull(updatedPayslip);
        Assert.Equal(5000m, updatedPayslip.GrossSalary);
        Assert.Equal(300m, updatedPayslip.IncomeTax);
        Assert.Equal(400m, updatedPayslip.SocialInsurance);
        Assert.Equal(50m, updatedPayslip.TotalOtherDeductions);
        Assert.Equal(4250m, updatedPayslip.NetSalary);

        // 4. Edge case: month before hire month (2026-01 < 2026-02) -> 400 Bad Request
        var preHireRes = await client.GetAsync($"/api/employees/{employee.Id}/payslip?month=2026-01");
        Assert.Equal(HttpStatusCode.BadRequest, preHireRes.StatusCode);

        // 5. Edge case: inactive employee -> 400 Bad Request
        var deactivateRequest = updateRequest with { Status = EmployeeStatus.Inactive };
        var deactivateRes = await client.PutAsJsonAsync($"/api/employees/{employee.Id}", deactivateRequest, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, deactivateRes.StatusCode);

        var inactivePayslipRes = await client.GetAsync($"/api/employees/{employee.Id}/payslip?month=2026-03");
        Assert.Equal(HttpStatusCode.BadRequest, inactivePayslipRes.StatusCode);
    }
}
