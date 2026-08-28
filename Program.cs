using System.Text.Json.Serialization;
using AulaBackend.Api.Data;
using AulaBackend.Api.Middleware;
using AulaBackend.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace AulaBackend.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Registro de Controllers com suporte a Enum como texto
        builder.Services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        }).AddXmlSerializerFormatters();

        // OpenAPI e ProblemDetails
        builder.Services.AddOpenApi();
        builder.Services.AddProblemDetails();

        // Conexão SQLite
        string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                                  ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada.");

        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite(connectionString);
        });

        // Injeção de Dependência
        builder.Services.AddScoped<IFranquiaService, FranquiaService>();

        var app = builder.Build();

        // Executa as Migrations automaticamente ao iniciar
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.Migrate();
        }

        // Middleware customizado
        app.UseMiddleware<RequestLoggingMiddleware>();

        // Swagger / OpenAPI no ambiente de desenvolvimento
        if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "API Gestão de Franquias - V1");
        
        // Altere esta linha:
        options.DocumentTitle = "Sistema de Gestão de Franquias";
    });
}

        // Redirecionamento da rota raiz para o Swagger
        app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

        // Health Check
        app.MapGet("/health", () => Results.Ok(new
        {
            status = "ok",
            sistema = "Sistema de Gestao de Franquias",
            dataHoraUtc = DateTime.UtcNow
        })).WithName("Saude").WithTags("Infraestrutura");

        app.MapControllers();

        app.Run();
    }
}