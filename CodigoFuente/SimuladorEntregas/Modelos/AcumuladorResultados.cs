namespace SimuladorEntregas.Modelos;

/// <summary>
/// Acumula conteos y la suma de segundos de varias entregas.
/// Guarda solo totales enteros. El promedio y los porcentajes se obtienen al crear el resultado.
/// Cada instancia es independiente, así que la versión paralela podrá llenar varias y combinarlas.
/// </summary>
public sealed class AcumuladorResultados
{
    public int CantidadEntregas { get; private set; }

    public long SumaTotalSegundos { get; private set; }

    public int? TiempoMinimoSegundos { get; private set; }

    public int? TiempoMaximoSegundos { get; private set; }

    public int CantidadEntregasHasta30Minutos { get; private set; }

    public int CantidadEntregasSuperioresA45Minutos { get; private set; }

    /// <summary>
    /// Incorpora una entrega. La suma usa long porque un millón de entregas de 3000 segundos
    /// produce 3 000 000 000, un valor que no cabe en int.
    /// </summary>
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

    /// <summary>
    /// Une otro acumulador parcial. No recalcula promedios ni porcentajes.
    /// </summary>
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
