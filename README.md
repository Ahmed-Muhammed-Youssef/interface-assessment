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
