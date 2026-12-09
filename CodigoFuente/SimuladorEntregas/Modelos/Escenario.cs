namespace SimuladorEntregas.Modelos;

/// <summary>
/// Datos de una entrega generados de antemano.
/// La ejecución secuencial y la paralela deben reutilizar el mismo escenario.
/// </summary>
public sealed class Escenario
{
    public const string NombrePrimerTramo = "Centro de distribución a avenida principal";
    public const string NombreSegundoTramo = "Avenida principal a zona residencial";
    public const string NombreTercerTramo = "Zona residencial al destino";

    /// <summary>
    /// Crea el escenario con los tres tramos oficiales y los valores de tráfico indicados.
    /// </summary>
    public static Escenario Crear(int identificador, int traficoPrimerTramo, int traficoSegundoTramo, int traficoTercerTramo)
    {
        return new Escenario(
            identificador,
            new Tramo(NombrePrimerTramo, Tramo.TiempoBaseCentroAAvenidaSegundos, traficoPrimerTramo),
            new Tramo(NombreSegundoTramo, Tramo.TiempoBaseAvenidaAZonaSegundos, traficoSegundoTramo),
            new Tramo(NombreTercerTramo, Tramo.TiempoBaseZonaADestinoSegundos, traficoTercerTramo));
    }

    public Escenario(int identificador, Tramo primerTramo, Tramo segundoTramo, Tramo tercerTramo)
    {
        ArgumentNullException.ThrowIfNull(primerTramo);
        ArgumentNullException.ThrowIfNull(segundoTramo);
        ArgumentNullException.ThrowIfNull(tercerTramo);

        Identificador = identificador;
        PrimerTramo = primerTramo;
        SegundoTramo = segundoTramo;
        TercerTramo = tercerTramo;
    }

    public int Identificador { get; }

    public Tramo PrimerTramo { get; }

    public Tramo SegundoTramo { get; }

    public Tramo TercerTramo { get; }

    /// <summary>
    /// Suma los tres tramos, ya expresados en segundos, y devuelve el resultado de la entrega.
    /// </summary>
    public ResultadoEntrega CalcularResultado()
    {
        return new ResultadoEntrega(
            Identificador,
            PrimerTramo.TiempoSegundos,
            SegundoTramo.TiempoSegundos,
            TercerTramo.TiempoSegundos);
    }
}
