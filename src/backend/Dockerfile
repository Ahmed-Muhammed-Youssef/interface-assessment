FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]
COPY ["src/backend/Payroll.SharedKernel/Payroll.SharedKernel.csproj", "src/backend/Payroll.SharedKernel/"]
COPY ["src/backend/Payroll.Domain/Payroll.Domain.csproj", "src/backend/Payroll.Domain/"]
COPY ["src/backend/Payroll.Application/Payroll.Application.csproj", "src/backend/Payroll.Application/"]
COPY ["src/backend/Payroll.Infrastructure/Payroll.Infrastructure.csproj", "src/backend/Payroll.Infrastructure/"]
COPY ["src/backend/Payroll.Api/Payroll.Api.csproj", "src/backend/Payroll.Api/"]

RUN dotnet restore "src/backend/Payroll.Api/Payroll.Api.csproj"

COPY ["src/backend/", "src/backend/"]
WORKDIR "/src/src/backend/Payroll.Api"
RUN dotnet publish "Payroll.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Payroll.Api.dll"]
