using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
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
builder.Services.AddScoped<RegistroEleccionPlan>();
builder.Services.Configure<OpcionesTokenAcceso>(
    builder.Configuration.GetSection(OpcionesTokenAcceso.Seccion));

// Instrucciones de pago manual que se muestran al elegir plan (HU-20).
builder.Services.Configure<OpcionesPagoManual>(
    builder.Configuration.GetSection(OpcionesPagoManual.Seccion));

// Portal: ingreso con Google y sesión de las administradoras (HU-02).
builder.Services.AddSesionPortal(builder.Configuration, builder.Environment.IsDevelopment());

// Protección contra envíos automatizados del test y de la elección de plan (spec 02, seguridad):
// hasta 10 envíos cada 10 minutos por dirección IP (20 para el ingreso al Portal).
builder.Services.AddRateLimiter(opciones =>
{
    opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opciones.AddPolicy(TestEfcaController.PoliticaEnvio, contexto => LimitePorIp(contexto, 10));
    opciones.AddPolicy(EleccionPlanController.PoliticaEnvio, contexto => LimitePorIp(contexto, 10));
    opciones.AddPolicy(SesionController.PoliticaIngreso, contexto => LimitePorIp(contexto, 20));
});

var app = builder.Build();

if (app.Services.GetRequiredService<IOptions<OpcionesPagoManual>>().Value.DatosPago() is null)
{
    app.Logger.LogWarning(
        "Faltan datos en la sección PagoManual: al elegir plan no se muestran los datos para transferir.");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();

static RateLimitPartition<string> LimitePorIp(HttpContext contexto, int envios) =>
    RateLimitPartition.GetFixedWindowLimiter(
        contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = envios,
            Window = TimeSpan.FromMinutes(10),
        });

// Visible para los tests de integración.
public partial class Program;
