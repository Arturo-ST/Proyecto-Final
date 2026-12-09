using System.Collections.ObjectModel;
using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Mediciones;

/// <summary>
/// Tiempos de una configuración y, cuando corresponde, su comparación con la mediana secuencial.
/// Speedup, eficiencia y reducción salen de esas medianas. Si la validación falla, no se publican como válidos.
/// </summary>
public sealed class ResultadoMedicion
{
    private ResultadoMedicion(
        int cantidadEntregas,
        ConfiguracionMedicion configuracion,
        EstadisticasMedicion estadisticas,
        bool validacionAprobada,
        IReadOnlyList<DiferenciaResultado> diferencias,
        double? speedup,
        double? eficienciaNominal,
        double? reduccionPorcentual)
    {
        CantidadEntregas = cantidadEntregas;
        Configuracion = configuracion;
        Estadisticas = estadisticas;
        ValidacionAprobada = validacionAprobada;
        Diferencias = diferencias;
        Speedup = speedup;
        EficienciaNominal = eficienciaNominal;
        ReduccionPorcentual = reduccionPorcentual;
    }

    public int CantidadEntregas { get; }

    public ConfiguracionMedicion Configuracion { get; }

    public EstadisticasMedicion Estadisticas { get; }

    public bool ValidacionAprobada { get; }

    public IReadOnlyList<DiferenciaResultado> Diferencias { get; }

    /// <summary>
    /// Mediana secuencial dividida entre la mediana de esta configuración.
    /// Nulo en la referencia secuencial, cuando la validación falla o cuando la mediana paralela es cero.
    /// </summary>
    public double? Speedup { get; }

    /// <summary>
    /// Speedup dividido entre el grado máximo configurado, en porcentaje.
    /// Es nominal: no mide el uso real de la CPU. Es nula para el grado -1 y para la referencia secuencial.
    /// Puede superar 100.
    /// </summary>
    public double? EficienciaNominal { get; }

    /// <summary>
    /// Reducción del tiempo respecto de la mediana secuencial, en porcentaje.
    /// Un valor negativo indica que la versión paralela tardó más. Es nula si la mediana secuencial es cero.
    /// </summary>
    public double? ReduccionPorcentual { get; }

    public static ResultadoMedicion Crear(
        int cantidadEntregas,
        ConfiguracionMedicion configuracion,
        EstadisticasMedicion estadisticas,
        double medianaSecuencial,
        bool validacionAprobada,
        IEnumerable<DiferenciaResultado>? diferencias)
    {
        ArgumentNullException.ThrowIfNull(configuracion);
        ArgumentNullException.ThrowIfNull(estadisticas);

        if (double.IsNaN(medianaSecuencial) || double.IsInfinity(medianaSecuencial) || medianaSecuencial < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(medianaSecuencial), medianaSecuencial, "La mediana secuencial debe ser un tiempo finito y no negativo.");
        }

        var copia = new List<DiferenciaResultado>();
        if (diferencias is not null)
        {
            foreach (DiferenciaResultado diferencia in diferencias)
            {
                if (diferencia is null)
                {
                    throw new ArgumentException("La colección de diferencias no puede contener elementos nulos.", nameof(diferencias));
                }

                copia.Add(diferencia);
            }
        }

        double? speedup = null;
        double? eficiencia = null;
        double? reduccion = null;

        if (validacionAprobada && !configuracion.EsSecuencial)
        {
            speedup = CalcularSpeedup(medianaSecuencial, estadisticas.Mediana);
            eficiencia = CalcularEficienciaNominal(speedup, configuracion.GradoMaximoParalelismo);
            reduccion = CalcularReduccionPorcentual(medianaSecuencial, estadisticas.Mediana);
        }

        return new ResultadoMedicion(
            cantidadEntregas,
            configuracion,
            estadisticas,
            validacionAprobada,
            new ReadOnlyCollection<DiferenciaResultado>(copia),
            speedup,
            eficiencia,
            reduccion);
    }

    public static double? CalcularSpeedup(double medianaSecuencial, double medianaParalela)
    {
        if (medianaParalela == 0)
        {
            return null;
        }

        return medianaSecuencial / medianaParalela;
    }

    public static double? CalcularEficienciaNominal(double? speedup, int? gradoMaximoParalelismo)
    {
        if (speedup is null || gradoMaximoParalelismo is null || gradoMaximoParalelismo < 1)
        {
            return null;
        }

        return speedup.Value / gradoMaximoParalelismo.Value * 100.0;
    }

    public static double? CalcularReduccionPorcentual(double medianaSecuencial, double medianaParalela)
    {
        if (medianaSecuencial == 0)
        {
            return null;
        }

        return (medianaSecuencial - medianaParalela) / medianaSecuencial * 100.0;
    }
}
