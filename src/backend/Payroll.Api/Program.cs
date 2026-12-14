using Payroll.Api.Endpoints;
using Payroll.Application;
using Payroll.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Payroll API v1");
    });
}

var api = app.MapGroup("/api");
api.MapHealthEndpoints();

app.Run();
