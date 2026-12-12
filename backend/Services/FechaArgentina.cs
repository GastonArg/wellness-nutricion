namespace WellnessNutricion.Api.Services;

// "La fecha del día" es la de Argentina: con UTC, después de las 21 h ya sería mañana.
public static class FechaArgentina
{
    private static readonly TimeZoneInfo Zona =
        TimeZoneInfo.FindSystemTimeZoneById("America/Argentina/Buenos_Aires");

    public static DateOnly Hoy() => De(DateTimeOffset.UtcNow);

    public static DateOnly De(DateTimeOffset momento) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(momento, Zona).DateTime);
}
