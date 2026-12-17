using Microsoft.EntityFrameworkCore;
using Nous.Adapters.External;
using Nous.Adapters.Persistence;
using Nous.Adapters.WebApi.Middlewares;
using Nous.Adapters.WebApi.Modules.Auth;
using Nous.Adapters.WebApi.Modules.Catalog;
using Nous.Adapters.WebApi.Modules.Universities;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? throw new InvalidOperationException("Falta ConnectionStrings:Default (ver .env.example)");

// Adaptadores de salida
builder.Services.AddPersistence(connectionString);
builder.Services.AddExternalAdapters();

// Módulos: UNA línea por módulo. Cada dueño edita solo su archivo en Modules/<Módulo>/
builder.Services.AddAuthModule();          // CS-1
builder.Services.AddCatalogModule();       // CS-2
builder.Services.AddUniversitiesModule();  // CS-3

// Adaptador de entrada (HTTP)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks().AddDbContextCheck<NousDbContext>();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration["WEB_URL"] ?? "http://localhost:3000")
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

if (!app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

// Aplica las migraciones pendientes al iniciar (esquema core)
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<NousDbContext>().Database.Migrate();
}

app.Run();

// Permite usar WebApplicationFactory<Program> en las pruebas de integración
public partial class Program;
