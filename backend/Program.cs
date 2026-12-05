using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Registramos EF Core y configuramos PostgreSQL.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Swagger para documentar y probar nuestra API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

// Test EFCA: guardado y vigencia del token de acceso (spec 01 y 02).
builder.Services.AddScoped<RegistroTestEfca>();
builder.Services.Configure<OpcionesTokenAcceso>(
    builder.Configuration.GetSection(OpcionesTokenAcceso.Seccion));

// Protección contra envíos automatizados del test (spec 02, seguridad):
// hasta 10 envíos cada 10 minutos por dirección IP.
builder.Services.AddRateLimiter(opciones =>
{
    opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opciones.AddPolicy(TestEfcaController.PoliticaEnvio, contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(10),
            }));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Endpoint de prueba generado por ASP.NET Core.
var summaries = new[]
{
    "Freezing",
    "Bracing",
    "Chilly",
    "Cool",
    "Mild",
    "Warm",
    "Balmy",
    "Hot",
    "Sweltering",
    "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

// Endpoint temporal para comprobar la conexión con PostgreSQL.
app.MapGet("/db-test", async (ApplicationDbContext db) =>
{
    var conectado = await db.Database.CanConnectAsync();

    return conectado
        ? "Conexión con PostgreSQL OK 🐘"
        : "No se pudo conectar con PostgreSQL";
});

app.UseRateLimiter();

app.MapControllers();
app.Run();


record WeatherForecast(
    DateOnly Date,
    int TemperatureC,
    string? Summary)
{
    public int TemperatureF =>
        32 + (int)(TemperatureC / 0.5556);
}