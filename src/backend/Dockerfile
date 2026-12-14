FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["Payroll.SharedKernel/Payroll.SharedKernel.csproj", "Payroll.SharedKernel/"]
COPY ["Payroll.Domain/Payroll.Domain.csproj", "Payroll.Domain/"]
COPY ["Payroll.Application/Payroll.Application.csproj", "Payroll.Application/"]
COPY ["Payroll.Infrastructure/Payroll.Infrastructure.csproj", "Payroll.Infrastructure/"]
COPY ["Payroll.Api/Payroll.Api.csproj", "Payroll.Api/"]

RUN dotnet restore "Payroll.Api/Payroll.Api.csproj"

COPY . .
WORKDIR "/src/Payroll.Api"
RUN dotnet publish "Payroll.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Payroll.Api.dll"]
