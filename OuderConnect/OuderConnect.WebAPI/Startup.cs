using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OuderConnect.BLL.Extensions;
using OuderConnect.DAL;
using OuderConnect.DAL.Contexts;
using OuderConnect.WebAPI.Middleware;

namespace OuderConnect.WebAPI
{
    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy => policy
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
            });

            var connectionString = _configuration.GetConnectionString("Default") ?? "Data Source=ouderconnect.db";
            services.RegisterDataAccessServices(connectionString);
            services.RegisterServices(_configuration);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment environment)
        {
            // Zorgt ervoor dat de map voor de SQLite-database bestaat (bv. data/ouderconnect.db).
            var connectionString = _configuration.GetConnectionString("Default") ?? "Data Source=data/ouderconnect.db";
            var dataSource = new SqliteConnectionStringBuilder(connectionString).DataSource;
            if (!string.IsNullOrWhiteSpace(dataSource) &&
                !dataSource.Equals(":memory:", StringComparison.OrdinalIgnoreCase))
            {
                var directory = Path.GetDirectoryName(Path.GetFullPath(dataSource, environment.ContentRootPath));
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }

            // Zorgt ervoor dat de SQLite-database en tabellen bestaan bij de eerste start.
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<OuderConnectContext>();
                context.Database.EnsureCreated();
            }

            app.UseMiddleware<RequestLoggingMiddleware>();
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseCors("AllowAll");

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
