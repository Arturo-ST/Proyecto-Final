namespace SimuladorEntregas.Modelos;

public sealed class ResultadoEntrega
{
    public ResultadoEntrega(
        int identificadorSimulacion,
        int tiempoPrimerTramoSegundos,
        int tiempoSegundoTramoSegundos,
        int tiempoTercerTramoSegundos)
    {
        if (tiempoPrimerTramoSegundos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tiempoPrimerTramoSegundos), tiempoPrimerTramoSegundos, "El tiempo del tramo no puede ser negativo.");
        }

        if (tiempoSegundoTramoSegundos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tiempoSegundoTramoSegundos), tiempoSegundoTramoSegundos, "El tiempo del tramo no puede ser negativo.");
        }

        if (tiempoTercerTramoSegundos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tiempoTercerTramoSegundos), tiempoTercerTramoSegundos, "El tiempo del tramo no puede ser negativo.");
        }

        IdentificadorSimulacion = identificadorSimulacion;
        TiempoPrimerTramoSegundos = tiempoPrimerTramoSegundos;
        TiempoSegundoTramoSegundos = tiempoSegundoTramoSegundos;
        TiempoTercerTramoSegundos = tiempoTercerTramoSegundos;
        TiempoTotalSegundos = tiempoPrimerTramoSegundos + tiempoSegundoTramoSegundos + tiempoTercerTramoSegundos;
    }

    public int IdentificadorSimulacion { get; }

    public int TiempoPrimerTramoSegundos { get; }

    public int TiempoSegundoTramoSegundos { get; }

    public int TiempoTercerTramoSegundos { get; }

    public int TiempoTotalSegundos { get; }
}
