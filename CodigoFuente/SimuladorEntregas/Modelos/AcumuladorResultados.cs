namespace SimuladorEntregas.Modelos;

public sealed class AcumuladorResultados
{
    public int CantidadEntregas { get; private set; }

    // Un millón de entregas de 3000 s no cabe en int.
    public long SumaTotalSegundos { get; private set; }

    public int? TiempoMinimoSegundos { get; private set; }

    public int? TiempoMaximoSegundos { get; private set; }

    public int CantidadEntregasHasta30Minutos { get; private set; }

    public int CantidadEntregasSuperioresA45Minutos { get; private set; }

    public void Agregar(ResultadoEntrega resultado)
    {
        ArgumentNullException.ThrowIfNull(resultado);

        int tiempoSegundos = resultado.TiempoTotalSegundos;
        SumaTotalSegundos += tiempoSegundos;
        CantidadEntregas++;

        if (tiempoSegundos <= ResultadoSimulacion.LimiteEntregaRapidaSegundos)
        {
            CantidadEntregasHasta30Minutos++;
        }

        if (tiempoSegundos > ResultadoSimulacion.LimiteEntregaDemoradaSegundos)
        {
            CantidadEntregasSuperioresA45Minutos++;
        }

        if (TiempoMinimoSegundos is null || tiempoSegundos < TiempoMinimoSegundos)
        {
            TiempoMinimoSegundos = tiempoSegundos;
        }

        if (TiempoMaximoSegundos is null || tiempoSegundos > TiempoMaximoSegundos)
        {
            TiempoMaximoSegundos = tiempoSegundos;
        }
    }

    public void Combinar(AcumuladorResultados otro)
    {
        ArgumentNullException.ThrowIfNull(otro);

        SumaTotalSegundos += otro.SumaTotalSegundos;
        CantidadEntregas += otro.CantidadEntregas;
        CantidadEntregasHasta30Minutos += otro.CantidadEntregasHasta30Minutos;
        CantidadEntregasSuperioresA45Minutos += otro.CantidadEntregasSuperioresA45Minutos;
        TiempoMinimoSegundos = Menor(TiempoMinimoSegundos, otro.TiempoMinimoSegundos);
        TiempoMaximoSegundos = Mayor(TiempoMaximoSegundos, otro.TiempoMaximoSegundos);
    }

    public ResultadoSimulacion CrearResultado()
    {
        return new ResultadoSimulacion(
            CantidadEntregas,
            SumaTotalSegundos,
            TiempoMinimoSegundos,
            TiempoMaximoSegundos,
            CantidadEntregasHasta30Minutos,
            CantidadEntregasSuperioresA45Minutos);
    }

    private static int? Menor(int? izquierda, int? derecha)
    {
        if (izquierda is null)
        {
            return derecha;
        }

        if (derecha is null)
        {
            return izquierda;
        }

        return Math.Min(izquierda.Value, derecha.Value);
    }

    private static int? Mayor(int? izquierda, int? derecha)
    {
        if (izquierda is null)
        {
            return derecha;
        }

        if (derecha is null)
        {
            return izquierda;
        }

        return Math.Max(izquierda.Value, derecha.Value);
    }
}
