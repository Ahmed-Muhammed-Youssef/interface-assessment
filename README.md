# Employee Management & Payroll Calculation

## Repository Branching
- `master`: Production-ready branch
- `Develop`: Main integration branch
- `feat/*` / `fix/*`: Feature and bugfix branches created from `Develop`

## Structure
- `src/backend`: ASP.NET Core 11 (.NET 11) Clean Architecture Minimal API (`Payroll.Domain`, `Payroll.Application`, `Payroll.Infrastructure`, `Payroll.Api`)
- `docker-compose.yml`: Local Docker orchestration for SQL Server 2022 and the Payroll API

## Running with Docker
1. Copy `.env.example` to `.env` and set a strong `MSSQL_SA_PASSWORD`.
2. Start services:
   ```bash
   docker compose up --build
   ```
3. Swagger UI will be available at `http://localhost:8080/swagger` (when running in `Development`).
