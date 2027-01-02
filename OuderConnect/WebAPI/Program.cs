using Application.Extensions;
using Infrastructure.Contexts;
using Infrastructure.Extensions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterApplication();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured in appsettings.json.");

// Maak het pad van de SQLite-database absoluut (ten opzichte van de content root) en zorg dat de map bestaat.
var sqliteBuilder = new SqliteConnectionStringBuilder(connectionString);
if (!string.IsNullOrWhiteSpace(sqliteBuilder.DataSource) &&
    !sqliteBuilder.DataSource.Equals(":memory:", StringComparison.OrdinalIgnoreCase) &&
    !Path.IsPathRooted(sqliteBuilder.DataSource))
{
    sqliteBuilder.DataSource = Path.GetFullPath(sqliteBuilder.DataSource, builder.Environment.ContentRootPath);

    var directory = Path.GetDirectoryName(sqliteBuilder.DataSource);
    if (!string.IsNullOrEmpty(directory))
    {
        Directory.CreateDirectory(directory);
    }

    connectionString = sqliteBuilder.ToString();
}

builder.Services.RegisterInfrastructure(connectionString);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Zorgt ervoor dat de SQLite-database en tabellen bestaan bij de eerste start.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<OuderConnectContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseRouting();

app.UseRequestLoggingMiddleware();
app.UseErrorHandlingMiddleware();

app.UseAuthorization();

app.MapControllers();

app.Run();
