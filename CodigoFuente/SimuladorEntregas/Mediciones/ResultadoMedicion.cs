using System.Collections.ObjectModel;
using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Mediciones;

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

    public double? Speedup { get; }

    public double? EficienciaNominal { get; }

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

        // Nominal: no mide la CPU y puede pasar de 100. El grado -1 no entra porque no tiene denominador.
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
