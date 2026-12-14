using System.Net.Http.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// La API completa con base en memoria, Google simulado y reloj controlado.
public sealed class AppDePrueba : IDisposable
{
    public const string Sofia = "sofia@pendiente.local";
    public const string CredencialInvalida = "invalida";

    private readonly RelojDePrueba _reloj = new();
    private readonly WebApplicationFactory<Program> _app;

    public HttpClient Cliente { get; }

    public AppDePrueba(params (string Clave, string Valor)[] pagoManual)
    {
        var nombreBase = Guid.NewGuid().ToString();

        _app = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            host.UseSetting("Google:ClientId", "id-de-prueba");
            host.UseSetting("SesionPortal:MinutosInactividad", "30");
            // Vacío salvo que el test lo pida: no depende de los user-secrets de cada computadora.
            foreach (var clave in (string[])["Alias", "Cbu", "Titular", "Banco", "WhatsApp", "Correo"])
            {
                host.UseSetting($"PagoManual:{clave}", pagoManual.FirstOrDefault(p => p.Clave == clave).Valor ?? "");
            }

            host.ConfigureTestServices(servicios =>
            {
                servicios.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                servicios.AddDbContext<ApplicationDbContext>(o => o.UseInMemoryDatabase(nombreBase));
                servicios.AddSingleton<IVerificadorGoogle, GoogleDePrueba>();
                servicios.PostConfigure<CookieAuthenticationOptions>(
                    CookieAuthenticationDefaults.AuthenticationScheme, o => o.TimeProvider = _reloj);
            });
        });
        Cliente = _app.CreateClient();

        ConBase(db => db.Database.EnsureCreated());
    }

    public Task<HttpResponseMessage> Ingresar(string email) =>
        Cliente.PostAsJsonAsync("/api/sesion/google", new { credencial = email });

    public void AvanzarReloj(TimeSpan tiempo) => _reloj.Avanzar(tiempo);

    public void ConBase(Action<ApplicationDbContext> accion)
    {
        using var alcance = _app.Services.CreateScope();
        accion(alcance.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }

    public void Dispose()
    {
        Cliente.Dispose();
        _app.Dispose();
    }

    // Simula a Google: la "credencial" es directamente el email de la cuenta.
    private sealed class GoogleDePrueba : IVerificadorGoogle
    {
        public Task<string?> ObtenerEmailAsync(string credencial) =>
            Task.FromResult(credencial == CredencialInvalida ? null : credencial);
    }

    private sealed class RelojDePrueba : TimeProvider
    {
        private DateTimeOffset _ahora = DateTimeOffset.UtcNow;

        public override DateTimeOffset GetUtcNow() => _ahora;

        public void Avanzar(TimeSpan tiempo) => _ahora += tiempo;
    }
}
