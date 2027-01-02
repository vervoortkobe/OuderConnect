using CardsBot.Core;

namespace CardsBot.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });

            builder.Services.AddOuderConnectBot();

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.MapOpenApi();
            }

            app.UseCors();

            // Eenvoudige health/probe-endpoints zodat GET/HEAD op de root en /api/ geen 404 meer geven.
            var probeMethods = new[] { "GET", "HEAD" };
            app.MapMethods("/", probeMethods, () => Results.Ok(new { status = "ok", service = "OuderConnectBot.API" }));
            app.MapMethods("/api", probeMethods, () => Results.Ok(new { status = "ok", service = "OuderConnectBot.API" }));
            app.MapMethods("/health", probeMethods, () => Results.Ok(new { status = "ok", service = "OuderConnectBot.API" }));

            app.MapControllers();

            app.Run();
        }
    }
}
