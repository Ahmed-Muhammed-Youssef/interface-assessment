# Employee Management & Payroll Calculation

## Prerequisites
- **.NET SDK**: `11.0.101+`
- **Node.js**: `26.x` LTS & **npm**: `11+`
- **Angular CLI**: `22.x` (`npm install -g @angular/cli@latest`)
- **Docker Desktop**: Required for the SQL Server 2022 database (and optional full-stack container run)

## Repository Branching
- `master`: Production-ready branch
- `Develop`: Main integration branch
- `feat/*` / `fix/*`: Feature and bugfix branches created from `Develop`

## Project Structure
- `Payroll.slnx`: Root .NET solution (`Directory.Build.props` & `Directory.Packages.props` under `/Solution Items/`)
- `src/backend`: ASP.NET Core 11 Clean Architecture + DDD Minimal API (`Payroll.SharedKernel`, `Payroll.Domain`, `Payroll.Application`, `Payroll.Infrastructure`, `Payroll.Api`)
- `src/frontend`: Angular 22 zoneless, signals-based, strict-TypeScript, pure-CSS SPA (`payroll-web`)
- `test/backend/api`: xUnit unit (`unit/`) and integration (`integration/`) test projects
- `docker-compose.yml`: Orchestrates `sqlserver`, `api`, and `frontend` (Nginx)

---

## Option 1: Run Locally for Development (Recommended)

### 1. Start SQL Server & Apply Migrations
```powershell
docker compose up -d --wait sqlserver
dotnet ef database update --project src/backend/Payroll.Infrastructure/Payroll.Infrastructure.csproj --startup-project src/backend/Payroll.Api/Payroll.Api.csproj
```

### 2. Start the ASP.NET Core Backend API (`http://localhost:5226`)
In one terminal:
```powershell
dotnet run --project src/backend/Payroll.Api/Payroll.Api.csproj --launch-profile http
```
- **API Base URL**: `http://localhost:5226/api`
- **Swagger UI**: `http://localhost:5226/swagger`
- **API Health**: `http://localhost:5226/api/health`
- **Database Health**: `http://localhost:5226/api/health/db`

### 3. Start the Angular 22 Frontend (`http://localhost:4200`)
In a second terminal:
```powershell
npm --prefix src/frontend install
npm --prefix src/frontend start
```
- **Web App**: `http://localhost:4200`
- Requests to `/api/*` are automatically forwarded to `http://localhost:5226` via `src/frontend/proxy.conf.json`.

---

## Option 2: Run Full Stack with Docker Compose

Optional: copy `.env.example` to `.env` to override `MSSQL_SA_PASSWORD` (defaults to the isolated dev password `PayrollDev_2026!`).

```powershell
docker compose up --build
```
- **Frontend (Nginx + `/api` proxy)**: `http://localhost:4200`
- **Backend API**: `http://localhost:8080` (`http://localhost:8080/swagger` in `Development`)
- **SQL Server**: `localhost,1433`

*(Note: After first startup of a fresh SQL Server volume, apply EF Core migrations against `localhost,1433` using the `dotnet ef database update` command above.)*

---

## Running Tests

### Backend Unit & Integration Tests
*(Ensure `payroll-sqlserver` is running via `docker compose up -d --wait sqlserver` before running integration tests.)*
```powershell
dotnet test Payroll.slnx
```

---

## Payslip Calculation, Rounding Rule & Assumptions

### Endpoint
`GET /api/employees/{id}/payslip?month=YYYY-MM` (example: `GET /api/employees/{id}/payslip?month=2026-03`)

### Formulas
1. **Gross Salary** = `BaseMonthlySalary + Sum(Allowances)`
2. **Progressive Income Tax** = Calculated across contiguous progressive tax brackets applied to **Monthly Gross Salary**
3. **Social Insurance** = `min(Round(BaseMonthlySalary * Rate, 2), Cap)` (or uncapped `Round(BaseMonthlySalary * Rate, 2)` when `Cap` is `null`)
4. **Net Salary** = `GrossSalary - IncomeTax - SocialInsurance - Sum(OtherDeductions)`

### Configuration (`src/backend/Payroll.Api/payroll-rules.json`)
Tax brackets, social insurance rate, and social insurance cap are loaded from `payroll-rules.json` via ASP.NET Core `IConfiguration` (`reloadOnChange: true`) and validated at startup (`ValidateOnStart()`):
- Brackets must start at `0`, be contiguous with no gaps or overlaps, and end with an open-ended (`"UpperBound": null`) top bracket.
- Default illustrative rules (not tied to any specific country):
  - `0` to `2,000`: `0%`
  - `2,000` to `5,000`: `10%`
  - Above `5,000`: `20%`
  - Social Insurance: `8%` (`0.08`) of base monthly salary, capped at `400.00`.

### Rounding Rule
- **Rule Chosen**: **Commercial Half-Up Rounding (`MidpointRounding.AwayFromZero`) to 2 decimal places** at each monetary component boundary:
  - Every `Money` amount (`BaseMonthlySalary`, each `Allowance`, and each `Deduction`) is rounded to `2` decimal places (`MidpointRounding.AwayFromZero`).
  - Each progressive tax bracket slice is rounded individually (`TaxAmount = Round(TaxableAmount * Rate, 2, AwayFromZero)`), and total `IncomeTax` is the exact sum of the rounded bracket slices so the itemized tax table always reconciles 100% with `IncomeTax`.
  - `SocialInsurance` is rounded to `2` decimal places (`MidpointRounding.AwayFromZero`) prior to applying the optional `Cap`.
  - `NetSalary` is computed via exact 2-decimal subtraction (`GrossSalary - IncomeTax - SocialInsurance - TotalOtherDeductions`), guaranteeing zero penny drift between displayed line items and final net pay.

### Edge Cases & Domain Assumptions
- **Allowances & Other Deductions Source**: Stored as recurring fixed monthly items (`EmployeeAllowances` and `EmployeeDeductions` tables) on the `Employee` aggregate (created/updated via `POST /api/employees` and `PUT /api/employees/{id}`). Duplicate item names per employee (case-insensitive) and non-positive item amounts (`<= 0`) are rejected; an employee with zero allowances or deductions simply has empty collections (`0.00` totals).
- **Salary Exactly on a Bracket Boundary**: Each bracket covers `(LowerBound, UpperBound]`. When `GrossSalary` equals a boundary (e.g., `2,000.00` or `5,000.00`), `0.00` spills into the next higher bracket.
- **Inactive & Soft-Deleted Employees**: Payslips can only be generated for `Active` employees (`Inactive` employees return `400 Bad Request`; soft-deleted employees return `404 Not Found` via the global query filter).
- **Hire Date & Pay Period**: `month` is required in `YYYY-MM` format. Months earlier than the employee's `HireDate` month (`YYYY-MM`) are rejected (`400 Bad Request`). Full monthly salary, allowances, and deductions apply starting in the hire month (no daily proration).
- **Social Insurance Cap Semantics**: When configured (`Cap != null`), `Cap` represents the maximum monthly social insurance deduction amount (`min(BaseMonthlySalary * Rate, Cap)`). Setting `"Cap": null` disables the cap.
- **Excess Deductions (`Net < 0`)**: If `OtherDeductions` exceed `GrossSalary - IncomeTax - SocialInsurance`, payslip generation fails with `400 Bad Request` rather than returning negative net pay.
- **Hire Date Timezone**: Client requests send the browser's IANA timezone via `X-Time-Zone` so "today" is evaluated in the user's local calendar date (falling back safely to UTC when omitted or unrecognized).
