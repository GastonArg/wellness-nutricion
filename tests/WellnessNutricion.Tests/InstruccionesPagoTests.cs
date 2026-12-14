using System.Net.Http.Json;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// HU-20: confirmación de plan e instrucciones de pago manual.
public sealed class InstruccionesPagoTests
{
    private const string Token = "token-de-prueba";

    private static readonly (string, string)[] Completa =
    [
        ("Alias", " wellness.prueba "), ("Cbu", "123"), ("Titular", "Titular de Prueba"),
        ("Banco", "Banco de Prueba"), ("WhatsApp", "+54 9 342 555-1234"), ("Correo", "pagos@ejemplo.com"),
    ];

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task CA01_ConPrecio_MuestraMontoYDatosDePago(bool conTest)
    {
        using var app = Crear(precio: 25000, Completa);

        var confirmado = await Confirmar(app, conTest);

        Assert.Equal(
            new PlanConfirmadoRespuesta(
                "Completo", 25000, "ARS",
                new DatosPagoRespuesta("wellness.prueba", "123", "Titular de Prueba", "Banco de Prueba"),
                new ContactoRespuesta("+5493425551234", "pagos@ejemplo.com")),
            confirmado);
    }

    [Fact]
    public async Task CA02_SinPrecio_NoMuestraDatosBancarios()
    {
        using var app = Crear(precio: null, Completa);

        var confirmado = await Confirmar(app, conTest: true);

        Assert.Null(confirmado.Precio);
        Assert.Null(confirmado.Pago);
        Assert.NotNull(confirmado.Contacto);
    }

    [Theory]
    [InlineData("Titular")]
    [InlineData("Alias", "Cbu")]
    [InlineData("WhatsApp", "Correo")]
    public async Task ConfiguracionIncompleta_NoMuestraDatosBancarios(params string[] faltan)
    {
        using var app = Crear(precio: 25000, Completa.Where(c => !faltan.Contains(c.Item1)).ToArray());

        Assert.Null((await Confirmar(app, conTest: true)).Pago);
    }

    [Fact]
    public async Task AlcanzaConUnMedioYUnCanal()
    {
        using var app = Crear(precio: 25000, ("Cbu", "123"), ("Titular", "T"), ("Correo", "pagos@ejemplo.com"));

        var confirmado = await Confirmar(app, conTest: true);

        Assert.Equal(new DatosPagoRespuesta(null, "123", "T", null), confirmado.Pago);
        Assert.Equal(new ContactoRespuesta(null, "pagos@ejemplo.com"), confirmado.Contacto);
    }

    [Fact]
    public async Task SiYaPago_RecibeElContactoYNoLosDatosBancarios()
    {
        using var app = Crear(precio: 25000, Completa);
        app.ConBase(db =>
        {
            var ana = db.Clientes.Single();
            (ana.PagoRecibido, ana.FechaPago) = (true, new DateOnly(2026, 9, 1));
            db.SaveChanges();
        });

        var abrir = await app.Cliente.GetAsync($"/api/eleccion-plan/{Token}");
        var cambiar = await app.Cliente.PutAsJsonAsync($"/api/eleccion-plan/{Token}", new { plan = "completo" });

        foreach (var texto in new[] { await abrir.Content.ReadAsStringAsync(), await cambiar.Content.ReadAsStringAsync() })
        {
            Assert.Contains("5493425551234", texto);
            Assert.DoesNotContain("wellness.prueba", texto);
        }
    }

    private static AppDePrueba Crear(decimal? precio, params (string, string)[] pagoManual)
    {
        var app = new AppDePrueba(pagoManual);
        app.ConBase(db =>
        {
            db.Planes.Single(p => p.Codigo == "completo").Precio = precio;
            db.Clientes.Add(new Cliente
            {
                Nombre = "Ana", Email = "ana@ejemplo.com", Telefono = "+5493428999567",
                TokenAcceso = Token, TokenVenceEn = DateTime.UtcNow.AddDays(1),
            });
            db.SaveChanges();
        });
        return app;
    }

    private static async Task<PlanConfirmadoRespuesta> Confirmar(AppDePrueba app, bool conTest)
    {
        var respuesta = conTest
            ? await app.Cliente.PutAsJsonAsync($"/api/eleccion-plan/{Token}", new { plan = "completo" })
            : await app.Cliente.PostAsJsonAsync("/api/eleccion-plan", new
            {
                plan = "completo", nombre = "Eva", email = "eva@ejemplo.com",
                codigoArea = "342", numeroTelefono = "8999567",
            });
        respuesta.EnsureSuccessStatusCode();
        return (await respuesta.Content.ReadFromJsonAsync<PlanConfirmadoRespuesta>())!;
    }
}
