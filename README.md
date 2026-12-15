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
