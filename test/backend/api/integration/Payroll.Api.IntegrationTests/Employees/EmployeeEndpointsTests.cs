using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Payroll.Api.Employees;
using Payroll.Application.Employees;
using Payroll.Domain.Employees.Enums;
using Payroll.Infrastructure.Persistence;

namespace Payroll.Api.IntegrationTests.Employees;

public class EmployeeEndpointsTests(PayrollApiWebApplicationFactory factory)
    : IClassFixture<PayrollApiWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly DateOnly PastHireDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-15));

    [Fact]
    public async Task CrudLifecycle_CreateListUpdateStatusAndSoftDelete_WorksEndToEnd()
    {
        var client = factory.CreateClient();

        // 1. Create first employee -> creates normalized Department and JobTitle
        var createFirst = new CreateEmployeeRequest(
            "Alice Johnson",
            "Alice.Johnson@Company.com",
            "Backend Engineer",
            "Engineering",
            PastHireDate,
            6500m);

        var createResponse = await client.PostAsJsonAsync("/api/employees", createFirst, JsonOptions);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<EmployeeResponse>(JsonOptions);
        Assert.NotNull(created);
        Assert.Equal("Alice Johnson", created.FullName);
        Assert.Equal("alice.johnson@company.com", created.Email);
        Assert.Equal("Backend Engineer", created.JobTitle);
        Assert.Equal("Engineering", created.Department);
        Assert.Equal(6500m, created.BaseMonthlySalary);
        Assert.Equal(EmployeeStatus.Active, created.Status);

        // 2. Create second employee with different casing for Department and JobTitle -> reuses normalized rows
        var createSecond = new CreateEmployeeRequest(
            "Bob Martin",
            "bob.martin@company.com",
            "  backend engineer ",
            " engineering ",
            PastHireDate.AddDays(-5),
            7000m);

        var secondResponse = await client.PostAsJsonAsync("/api/employees", createSecond, JsonOptions);
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);
        var secondCreated = await secondResponse.Content.ReadFromJsonAsync<EmployeeResponse>(JsonOptions);
        Assert.NotNull(secondCreated);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PayrollDbContext>();
            Assert.Equal(1, await db.Departments.CountAsync(d => d.Name == "Engineering"));
            Assert.Equal(1, await db.JobTitles.CountAsync(j => j.Title == "Backend Engineer"));
        }

        // 3. Get by ID
        var getResponse = await client.GetAsync($"/api/employees/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        // 4. List with search + paging
        var listResponse = await client.GetFromJsonAsync<PagedResponse<EmployeeResponse>>(
            "/api/employees?page=1&pageSize=20&search=Alice&department=Engineering",
            JsonOptions);

        Assert.NotNull(listResponse);
        Assert.Single(listResponse.Items);
        Assert.Equal(created.Id, listResponse.Items[0].Id);
        Assert.Equal(1, listResponse.TotalPages);

        // 5. Update employee including status change to Inactive and back to Active (separate from SoftDelete)
        var updateToInactive = new UpdateEmployeeRequest(
            "Alice M. Johnson",
            "alice.johnson@company.com",
            "Staff Engineer",
            "Platform",
            PastHireDate.AddDays(-2),
            8200m,
            EmployeeStatus.Inactive);

        var updateResponse = await client.PutAsJsonAsync($"/api/employees/{created.Id}", updateToInactive, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updated = await updateResponse.Content.ReadFromJsonAsync<EmployeeResponse>(JsonOptions);
        Assert.NotNull(updated);
        Assert.Equal("Alice M. Johnson", updated.FullName);
        Assert.Equal("Staff Engineer", updated.JobTitle);
        Assert.Equal("Platform", updated.Department);
        Assert.Equal(8200m, updated.BaseMonthlySalary);
        Assert.Equal(EmployeeStatus.Inactive, updated.Status);

        var updateToActive = updateToInactive with { Status = EmployeeStatus.Active };
        var reactivateResponse = await client.PutAsJsonAsync($"/api/employees/{created.Id}", updateToActive, JsonOptions);
        Assert.Equal(HttpStatusCode.OK, reactivateResponse.StatusCode);

        var reactivated = await reactivateResponse.Content.ReadFromJsonAsync<EmployeeResponse>(JsonOptions);
        Assert.NotNull(reactivated);
        Assert.Equal(EmployeeStatus.Active, reactivated.Status);

        // 7. Soft delete -> excluded by global query filter, preserved in DB with IsDeleted=true, email reusable
        var deleteResponse = await client.DeleteAsync($"/api/employees/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getAfterDelete = await client.GetAsync($"/api/employees/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PayrollDbContext>();
            var softDeletedRow = await db.Employees
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == created.Id);

            Assert.NotNull(softDeletedRow);
            Assert.True(softDeletedRow.IsDeleted);
            Assert.NotNull(softDeletedRow.DeletedAtUtc);
            Assert.Equal(EmployeeStatus.Active, softDeletedRow.Status);
        }

        // Re-creating with same email after soft delete succeeds due to filtered unique index [IsDeleted] = 0
        var recreateResponse = await client.PostAsJsonAsync("/api/employees", createFirst, JsonOptions);
        Assert.Equal(HttpStatusCode.Created, recreateResponse.StatusCode);
    }

    [Fact]
    public async Task CreateEmployee_WithDuplicateActiveEmail_ReturnsConflict()
    {
        var client = factory.CreateClient();
        var request = new CreateEmployeeRequest(
            "Unique Test",
            "unique.conflict@company.com",
            "Analyst",
            "Finance",
            PastHireDate,
            5000m);

        var first = await client.PostAsJsonAsync("/api/employees", request, JsonOptions);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var duplicate = await client.PostAsJsonAsync("/api/employees", request, JsonOptions);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task CreateEmployee_WithFutureHireDate_ReturnsBadRequest()
    {
        var client = factory.CreateClient();
        var request = new CreateEmployeeRequest(
            "Invalid Date",
            "invalid.date@company.com",
            "Analyst",
            "Finance",
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
            5000m);

        var response = await client.PostAsJsonAsync("/api/employees", request, JsonOptions);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateEmployee_WithXTimeZoneHeader_ResolvesTodayInClientTimeZone()
    {
        var client = factory.CreateClient();
        const string furthestTimeZoneId = "Pacific/Kiritimati";
        var tz = TimeZoneInfo.FindSystemTimeZoneById(furthestTimeZoneId);
        var clientLocalToday = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz).DateTime);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/api/employees")
        {
            Content = JsonContent.Create(
                new CreateEmployeeRequest(
                    "Timezone Test",
                    "tz.test@company.com",
                    "Engineer",
                    "Engineering",
                    clientLocalToday,
                    5200m),
                options: JsonOptions)
        };
        httpRequest.Headers.Add("X-Time-Zone", furthestTimeZoneId);

        var response = await client.SendAsync(httpRequest);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
