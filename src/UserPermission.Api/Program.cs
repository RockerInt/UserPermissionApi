using UserPermission.Application;
using UserPermission.Infrastructure;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

// Add services to the container.
// Configures and adds application-specific services, including MediatR handlers.
builder.Services.AddApplication();
// Configures and adds infrastructure-specific services, such as repository implementations and persistence settings.
builder.Services.AddInfrastructure(builder.Configuration);

// Adds controllers to the service collection, enabling MVC/API functionality.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

Log.CloseAndFlush();

public partial class Program { }