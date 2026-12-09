using System.Globalization;

namespace SimuladorEntregas.Modelos;

/// <summary>
/// Indicadores de un conjunto de entregas.
/// El promedio y los porcentajes se calculan aquí, cuando la acumulación ya terminó.
/// </summary>
public sealed class ResultadoSimulacion
{
    public const int LimiteEntregaRapidaSegundos = 1800;
    public const int LimiteEntregaDemoradaSegundos = 2700;
    public const string TextoNoAplicable = "No aplicable";

    public ResultadoSimulacion(
        int cantidadEntregas,
        long sumaTotalSegundos,
        int? tiempoMinimoSegundos,
        int? tiempoMaximoSegundos,
        int cantidadEntregasHasta30Minutos,
        int cantidadEntregasSuperioresA45Minutos)
    {
        if (cantidadEntregas < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadEntregas), cantidadEntregas, "La cantidad de entregas no puede ser negativa.");
        }

        if (sumaTotalSegundos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sumaTotalSegundos), sumaTotalSegundos, "La suma de segundos no puede ser negativa.");
        }

        if (cantidadEntregasHasta30Minutos < 0 || cantidadEntregasHasta30Minutos > cantidadEntregas)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadEntregasHasta30Minutos), cantidadEntregasHasta30Minutos, "La cantidad de entregas rápidas no es coherente.");
        }

        if (cantidadEntregasSuperioresA45Minutos < 0 || cantidadEntregasSuperioresA45Minutos > cantidadEntregas)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadEntregasSuperioresA45Minutos), cantidadEntregasSuperioresA45Minutos, "La cantidad de entregas demoradas no es coherente.");
        }

        if (cantidadEntregasHasta30Minutos + cantidadEntregasSuperioresA45Minutos > cantidadEntregas)
        {
            throw new ArgumentException("Una entrega no puede ser rápida y demorada a la vez.");
        }

        if (cantidadEntregas == 0)
        {
            if (sumaTotalSegundos != 0 || tiempoMinimoSegundos is not null || tiempoMaximoSegundos is not null)
            {
                throw new ArgumentException("Sin entregas no hay suma, mínimo ni máximo.");
            }
        }
        else if (tiempoMinimoSegundos is null || tiempoMaximoSegundos is null || tiempoMinimoSegundos > tiempoMaximoSegundos)
        {
            throw new ArgumentException("Con entregas, el mínimo y el máximo deben existir y el mínimo no puede superar al máximo.");
        }

        CantidadEntregas = cantidadEntregas;
        SumaTotalSegundos = sumaTotalSegundos;
        TiempoMinimoSegundos = tiempoMinimoSegundos;
        TiempoMaximoSegundos = tiempoMaximoSegundos;
        CantidadEntregasHasta30Minutos = cantidadEntregasHasta30Minutos;
        CantidadEntregasSuperioresA45Minutos = cantidadEntregasSuperioresA45Minutos;

        if (cantidadEntregas == 0)
        {
            return;
        }

        PromedioSegundos = (double)sumaTotalSegundos / cantidadEntregas;
        PorcentajeEntregasHasta30Minutos = (double)cantidadEntregasHasta30Minutos / cantidadEntregas * 100.0;
        PorcentajeEntregasSuperioresA45Minutos = (double)cantidadEntregasSuperioresA45Minutos / cantidadEntregas * 100.0;

        long segundosDelPromedio = sumaTotalSegundos % cantidadEntregas == 0
            ? sumaTotalSegundos / cantidadEntregas
            : (long)Math.Floor(PromedioSegundos.Value);

        MinutosPromedio = (int)(segundosDelPromedio / Tramo.SegundosPorMinuto);
        SegundosRestantesPromedio = (int)(segundosDelPromedio % Tramo.SegundosPorMinuto);
    }

    public int CantidadEntregas { get; }

    public long SumaTotalSegundos { get; }

    public int? TiempoMinimoSegundos { get; }

    public int? TiempoMaximoSegundos { get; }

    public int CantidadEntregasHasta30Minutos { get; }

    public int CantidadEntregasSuperioresA45Minutos { get; }

    public double? PromedioSegundos { get; }

    public double? PorcentajeEntregasHasta30Minutos { get; }

    public double? PorcentajeEntregasSuperioresA45Minutos { get; }

    public int? MinutosPromedio { get; }

    public int? SegundosRestantesPromedio { get; }

    public string TextoPromedioSegundos => FormatearDosDecimales(PromedioSegundos);

    public string TextoPorcentajeEntregasHasta30Minutos => FormatearPorcentaje(PorcentajeEntregasHasta30Minutos);

    public string TextoPorcentajeEntregasSuperioresA45Minutos => FormatearPorcentaje(PorcentajeEntregasSuperioresA45Minutos);

    public string TextoTiempoMinimoSegundos => FormatearEntero(TiempoMinimoSegundos);

    public string TextoTiempoMaximoSegundos => FormatearEntero(TiempoMaximoSegundos);

    public string TextoDuracionPromedio =>
        MinutosPromedio is int minutos && SegundosRestantesPromedio is int segundos
            ? $"{minutos} minutos y {segundos} segundos"
            : TextoNoAplicable;

    private static string FormatearDosDecimales(double? valor)
    {
        return valor is double numero
            ? numero.ToString("0.00", CultureInfo.InvariantCulture)
            : TextoNoAplicable;
    }

    private static string FormatearPorcentaje(double? valor)
    {
        return valor is double numero
            ? numero.ToString("0.00", CultureInfo.InvariantCulture) + "%"
            : TextoNoAplicable;
    }

    private static string FormatearEntero(int? valor)
    {
        return valor is int numero
            ? numero.ToString(CultureInfo.InvariantCulture)
            : TextoNoAplicable;
    }
}
