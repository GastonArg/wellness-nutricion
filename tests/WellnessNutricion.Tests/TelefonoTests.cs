using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// Regla 4.8 del modelo V5.0 y HU-15 CA-04 / CA-05.
public class TelefonoTests
{
    [Theory]
    [InlineData("342", "8999567", "+5493428999567")]
    [InlineData("0342", "15 899-9567", "+5493428999567")] // HU-15 CA-04
    [InlineData("(0342)", "899.9567", "+5493428999567")]
    [InlineData("11", "5555-1234", "+5491155551234")]
    [InlineData("011", "15 5555 1234", "+5491155551234")]
    [InlineData("3464", "445566", "+5493464445566")]
    [InlineData("342", "1567890", "+5493421567890")] // 15 propio del número: no sobra, no se quita
    public void Normaliza(string area, string numero, string esperado) =>
        Assert.Equal(esperado, Telefono.Normalizar(area, numero));

    [Theory]
    [InlineData("342", "899956")] // 9 dígitos
    [InlineData("342", "89995678")] // 11 dígitos
    [InlineData("3", "428999567")] // código de área corto
    [InlineData("34289", "99567")] // código de área largo
    [InlineData("342", "899956a")]
    [InlineData("+54", "93428999567")]
    [InlineData("342", "٨٩٩٩٥٦٧")] // solo dígitos 0-9
    [InlineData("", "")]
    [InlineData(null, null)]
    [InlineData("342", "")]
    public void Rechaza(string? area, string? numero) =>
        Assert.Null(Telefono.Normalizar(area, numero));
}
