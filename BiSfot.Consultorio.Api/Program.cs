using BiSfot.Consultorio.Api.Extensions;
using BiSfot.Consultorio.Api.Middlewares;
using BiSoft.Consultorio.Infraestructura.Contexts;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace BiSfot.Consultorio.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                var builder = WebApplication.CreateBuilder(args);
                var connetionString = builder.Configuration["DatabaseConnections:Consultorio:ConnectionString"];

                // Inyeccion de servicios
                builder.Services.AddCustomServices();

                // Inyeccion de contectos
                builder.Services.AddDbContext<ConsultorioContext>(options => options.UseSqlite(connetionString));

                // Configuracion del logger
                Log.Logger = new LoggerConfiguration()
                    .WriteTo.SQLite(
                        sqliteDbPath: "Logs/Logs.db",
                        tableName: "Logs",
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information
                    ).CreateLogger();
                // Todo: Agregar Serilog: builder.Services.AddSerilog();

                // OpenApi
                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen();

                // CORS
                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("AllowAll", policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader();
                    });
                });

                // Add services to the container.
                builder.Services.AddAuthorization();

                // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
                builder.Services.AddOpenApi();

                var app = builder.Build();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.MapOpenApi();
                }

                app.UseMiddleware<ErrorHandlerMiddleware>();

                app.UseHttpsRedirection();

                app.UseAuthorization();

                app.MapEndpoinds();
                               
                // OpenApi
                app.UseSwagger();
                app.UseSwaggerUI();

                // CORS
                app.UseCors("AllowAll");

                app.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Application start-up failed: {ex.Message}");
                Console.ReadKey();
                Environment.Exit(1);
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}