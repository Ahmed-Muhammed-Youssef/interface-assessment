# Employee Management & Payroll Calculation

## Repository Branching
- `master`: Production-ready branch
- `Develop`: Main integration branch
- `feat/*` / `fix/*`: Feature and bugfix branches created from `Develop`

## Structure
- `src/backend`: ASP.NET Core 11 (.NET 11) Clean Architecture Minimal API (`Payroll.Domain`, `Payroll.Application`, `Payroll.Infrastructure`, `Payroll.Api`)
- `docker-compose.yml`: Local Docker orchestration for SQL Server 2022 and the Payroll API

## Running with Docker
1. Start the SQL Server container only (for running the API locally via `dotnet run --project src/backend/Payroll.Api`):
   ```bash
   docker compose up -d sqlserver
   ```
2. Or start both SQL Server and the API container:
   ```bash
   docker compose up --build
   ```
3. Endpoints in `Development`:
   - Swagger UI: `/swagger`
   - API health: `/api/health`
   - Database health check: `/api/health/db`
