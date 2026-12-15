# Employee Management & Payroll Calculation

## Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (running)

## Run the Project

```bash
docker compose up --build
```

This single command builds and starts SQL Server 2022, automatically applies EF Core database migrations, launches the ASP.NET Core API, and serves the Angular frontend.

### Endpoints
- **Web Application**: `http://localhost:4200`
- **Backend API**: `http://localhost:8080/api`
- **Swagger UI**: `http://localhost:8080/swagger`
- **API Health**: `http://localhost:8080/api/health`
- **Database Health**: `http://localhost:8080/api/health/db`

### Seed data
On first start, compose sets `SeedData__Enabled=true`, so the API seeds 3 departments, 3 job titles and 4 employees (one inactive, to show the inactive-payslip rule). Seeding is skipped if any employee exists. Migrations and seeding run only in the `Development` environment.

### Run tests
```bash
dotnet test Payroll.slnx
```
Unit tests need nothing external. The integration tests (`test/backend/api/integration`) need SQL Server on `localhost:1433`, so start it first with `docker compose up -d sqlserver`. CI starts it as a service container.

## API

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/employees?page=&pageSize=&search=&department=` | Paged list; search matches name, email, department or job title; filter by department |
| GET | `/api/employees/{id}` | Get one employee |
| POST | `/api/employees` | Create |
| PUT | `/api/employees/{id}` | Update |
| DELETE | `/api/employees/{id}` | Soft delete |
| GET | `/api/employees/{id}/payslip?month=2026-03` | Monthly payslip |

Errors use RFC 7807 Problem Details with an `errorCode` extension: 400 for validation and business-rule errors (for example, a payslip for an inactive employee), 404 for not found, 409 for a duplicate email, and 500 for anything unexpected.

## Architecture

Clean Architecture, split into one project per layer. Dependencies point inward.

```
Payroll.Api             Minimal API endpoints, global exception handler, Result -> HTTP mapping
Payroll.Application     One handler per use case (CreateEmployee, ListEmployees, GeneratePayslip...)
Payroll.Domain          Employee and Payslip aggregates, value objects, repository interfaces
Payroll.Infrastructure  EF Core DbContext, repositories, migrations, config-based payroll rules
Payroll.SharedKernel    Money, Result/Error, base entity types
```

- **Business rules live in the domain.** `Employee.Create` enforces the field rules and `Payslip.Generate` does the whole calculation. Endpoints only map HTTP to a handler, and Angular components only call services and stores.
- **Persistence sits behind interfaces.** `IEmployeeRepository`, `IDepartmentRepository`, `IJobTitleRepository` and `IUnitOfWork` are declared in Domain and implemented in Infrastructure. Unit tests swap them for in-memory fakes.
- **Payroll rules come from config.** `IPayrollRulesProvider` reads `payroll-rules.json`, so tax brackets, the insurance rate and the cap change without code changes.
- **Errors are values.** Handlers return `Result<T>`, and one extension maps them to Problem Details. Unexpected exceptions go to a single `GlobalExceptionHandler`, so endpoints have no try/catch.
- **Minimal APIs** were chosen because there are few endpoints. Controllers would add ceremony without adding structure.
- **Extending it:** a new deduction type is a new pay component; a new tax rule is config or a new rule object; a new module such as leave or attendance is a new folder in each layer with its own handlers and repositories.
- **Frontend:** Angular 22 standalone components, organised by feature (`employees/`, `payslips/`). Each feature has a signal-based store and an API service. One HTTP interceptor turns Problem Details into UI errors.

## Payroll calculation

```
Gross             = base salary + sum(allowances)
Income tax        = progressive brackets applied to gross
Social insurance  = min(base salary x rate, cap)
Net               = gross - income tax - social insurance - other deductions
```

The default rules are in `src/backend/Payroll.Api/payroll-rules.json`: 0% up to 2,000, 10% from 2,000 to 5,000, 20% above 5,000, and insurance at 8% of base salary capped at 400.

**Rounding:** amounts are `decimal` rounded to 2 decimal places, half away from zero (`MidpointRounding.AwayFromZero`). Each bracket's tax is rounded before summing, so the payslip's per-bracket lines add up exactly to the total.

**Edge cases:**
- Inactive or deleted employees, and months before the hire month, return an error instead of a payslip.
- A salary exactly on a bracket boundary taxes nothing in the next bracket, because brackets are lower-exclusive.
- An employee with no allowances gets an empty list and a total of 0.
- The calculation is rejected if tax plus insurance exceeds gross, or if other deductions exceed the remaining net, so net pay is never negative.

## Assumptions

- The payslip month is a calendar month. There is no proration for a partial first month.
- Tax is calculated on gross (base plus allowances). Social insurance is calculated on base salary only.
- Allowances and deductions are fixed monthly amounts stored per employee.
- Currency is not modelled because there is a single implicit currency.
- Delete is a soft delete, and the email must be unique among non-deleted employees.
- "Today" for the future-hire-date rule uses the client's time zone (`X-Time-Zone` header, sent by an Angular interceptor) and falls back to UTC.

## Money

Money is a `Money` value object wrapping `decimal`, never `double`. `decimal` is base-10, so values like 0.1 are exact and sums don't drift. The value object also rejects negative amounts and applies the rounding rule in one place.

## Known limitations and next steps

- **No authentication.** Next would be JWT with HR and Employee roles, enforced by endpoint authorization policies.
- **Payslips are calculated on request, not stored.** Next would be persisting issued payslips so later rule changes don't alter history.
- **Rules have no effective dates.** Next would be versioning tax rules per period.
- **No frontend unit tests yet.** Vitest is configured, but there are no specs.
- **Integration tests need a running SQL Server.** Next would be Testcontainers.
- **Logging is the default ASP.NET Core logging.** Next would be structured logging, for example Serilog with JSON output.

## AI usage

See [`ai-usage/`](ai-usage/README.md).
