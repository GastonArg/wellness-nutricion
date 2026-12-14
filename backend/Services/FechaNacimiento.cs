namespace WellnessNutricion.Api.Services;

// La fecha de nacimiento es opcional; si se informa, debe ser de una persona adulta.
public static class FechaNacimiento
{
    // Devuelve el mensaje de error, o null si es válida o no se informó.
    public static string? Validar(DateOnly? fecha, DateOnly hoy)
    {
        if (fecha is not { } nacimiento)
        {
            return null;
        }

        if (nacimiento > hoy)
        {
            return "La fecha de nacimiento no puede ser futura.";
        }

        return nacimiento > hoy.AddYears(-18)
            ? "El programa es para personas adultas (18 años o más)."
            : null;
    }
}
