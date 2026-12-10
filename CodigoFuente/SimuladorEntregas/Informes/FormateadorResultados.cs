using System.Globalization;
using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Texto de indicadores, tiempos y barras. No recalcula promedios ni porcentajes: usa los que ya guardó el resultado.
/// </summary>
public static class FormateadorResultados
{
    private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;

    public readonly record struct FilaDeIndicador(string Nombre, string Texto);

    public static IReadOnlyList<FilaDeIndicador> Indicadores(ResultadoSimulacion resultado)
    {
        ArgumentNullException.ThrowIfNull(resultado);

        return
        [
            new FilaDeIndicador("Cantidad de entregas", Entero(resultado.CantidadEntregas)),
            new FilaDeIndicador("Suma total de segundos", FormatearTiempoAcumulado(resultado.SumaTotalSegundos)),
            new FilaDeIndicador("Tiempo mínimo", FormatearDuracionDeEntrega(resultado.TiempoMinimoSegundos)),
            new FilaDeIndicador("Tiempo máximo", FormatearDuracionDeEntrega(resultado.TiempoMaximoSegundos)),
            new FilaDeIndicador("Entregas de hasta 30 minutos", Entero(resultado.CantidadEntregasHasta30Minutos)),
            new FilaDeIndicador("Entregas superiores a 45 minutos", Entero(resultado.CantidadEntregasSuperioresA45Minutos)),
            new FilaDeIndicador("Promedio", FormatearPromedio(resultado)),
            new FilaDeIndicador("Porcentaje de entregas de hasta 30 minutos", resultado.TextoPorcentajeEntregasHasta30Minutos),
            new FilaDeIndicador("Porcentaje de entregas superiores a 45 minutos", resultado.TextoPorcentajeEntregasSuperioresA45Minutos)
        ];
    }

    public static string NombreComprensible(string nombreIndicador)
    {
        return nombreIndicador switch
        {
            nameof(ResultadoSimulacion.CantidadEntregas) => "Cantidad de entregas",
            nameof(ResultadoSimulacion.SumaTotalSegundos) => "Suma total de segundos",
            nameof(ResultadoSimulacion.TiempoMinimoSegundos) => "Tiempo mínimo",
            nameof(ResultadoSimulacion.TiempoMaximoSegundos) => "Tiempo máximo",
            nameof(ResultadoSimulacion.CantidadEntregasHasta30Minutos) => "Entregas de hasta 30 minutos",
            nameof(ResultadoSimulacion.CantidadEntregasSuperioresA45Minutos) => "Entregas superiores a 45 minutos",
            nameof(ResultadoSimulacion.PromedioSegundos) => "Promedio",
            nameof(ResultadoSimulacion.PorcentajeEntregasHasta30Minutos) => "Porcentaje de entregas de hasta 30 minutos",
            nameof(ResultadoSimulacion.PorcentajeEntregasSuperioresA45Minutos) => "Porcentaje de entregas superiores a 45 minutos",
            _ => nombreIndicador
        };
    }

    /// <summary>
    /// Muestra los segundos originales y el desglose en horas que pueden pasar de 24.
    /// No usa el formato hh:mm:ss de TimeSpan, que volvería a contar desde cero cada día.
    /// </summary>
    public static string FormatearTiempoAcumulado(long segundos)
    {
        if (segundos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(segundos), segundos, "El tiempo acumulado no puede ser negativo.");
        }

        long horas = segundos / 3600;
        long minutos = segundos % 3600 / 60;
        long resto = segundos % 60;
        return string.Create(
            Cultura,
            $"{segundos} segundos ({horas} horas, {minutos} minutos y {resto} segundos)");
    }

    public static string FormatearDuracionDeEntrega(int? segundos)
    {
        if (segundos is null)
        {
            return ResultadoSimulacion.TextoNoAplicable;
        }

        if (segundos.Value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(segundos), segundos, "La duración de una entrega no puede ser negativa.");
        }

        int minutos = segundos.Value / Tramo.SegundosPorMinuto;
        int resto = segundos.Value % Tramo.SegundosPorMinuto;
        return string.Create(Cultura, $"{segundos.Value} segundos ({minutos} minutos y {resto} segundos)");
    }

    public static string FormatearMilisegundos(double milisegundos)
    {
        return milisegundos.ToString("0.0000", Cultura) + " ms";
    }

    public static string FormatearCantidad(double valor)
    {
        return valor.ToString("0.0000", Cultura);
    }

    public static string FormatearOpcional(double? valor)
    {
        return valor is double numero ? FormatearCantidad(numero) : "No aplicable";
    }

    /// <summary>
    /// Conserva el valor numérico original. Un nulo se escribe como nulo, no como cero ni como "No aplicable".
    /// </summary>
    public static string FormatearValorOriginal(object? valor)
    {
        return valor switch
        {
            null => "nulo",
            double numero => numero.ToString("G17", Cultura),
            float numero => numero.ToString("G9", Cultura),
            IFormattable formattable => formattable.ToString(null, Cultura) ?? "nulo",
            _ => Convert.ToString(valor, Cultura) ?? "nulo"
        };
    }

    /// <summary>
    /// Barra proporcional al tiempo. El ancho sigue al mayor de los dos tiempos, sea el secuencial o el paralelo.
    /// </summary>
    public static string CrearBarra(string etiqueta, double milisegundos, double maximo, int ancho)
    {
        if (ancho < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(ancho), ancho, "El ancho de la barra debe ser positivo.");
        }

        int llenos = maximo <= 0
            ? 0
            : (int)Math.Round(milisegundos / maximo * ancho, MidpointRounding.AwayFromZero);
        llenos = Math.Clamp(llenos, 0, ancho);
        return etiqueta + " [" + new string('#', llenos) + new string('.', ancho - llenos) + "] " + FormatearMilisegundos(milisegundos);
    }

    private static string FormatearPromedio(ResultadoSimulacion resultado)
    {
        if (resultado.PromedioSegundos is null)
        {
            return ResultadoSimulacion.TextoNoAplicable;
        }

        return resultado.TextoPromedioSegundos + " segundos (" + resultado.TextoDuracionPromedio + ")";
    }

    private static string Entero(int valor)
    {
        return valor.ToString(Cultura);
    }
}
