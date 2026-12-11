using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Servicios;

public sealed class ValidadorResultados
{
    public const int CantidadDeIndicadores = 9;

    public ResultadoValidacion Comparar(ResultadoSimulacion secuencial, ResultadoSimulacion paralela)
    {
        ArgumentNullException.ThrowIfNull(secuencial);
        ArgumentNullException.ThrowIfNull(paralela);

        var diferencias = new List<DiferenciaResultado>(CantidadDeIndicadores);
        RegistrarSiDifiere(nameof(ResultadoSimulacion.CantidadEntregas), secuencial.CantidadEntregas, paralela.CantidadEntregas, diferencias);
        RegistrarSiDifiere(nameof(ResultadoSimulacion.SumaTotalSegundos), secuencial.SumaTotalSegundos, paralela.SumaTotalSegundos, diferencias);
        RegistrarSiDifiere(nameof(ResultadoSimulacion.TiempoMinimoSegundos), secuencial.TiempoMinimoSegundos, paralela.TiempoMinimoSegundos, diferencias);
        RegistrarSiDifiere(nameof(ResultadoSimulacion.TiempoMaximoSegundos), secuencial.TiempoMaximoSegundos, paralela.TiempoMaximoSegundos, diferencias);
        RegistrarSiDifiere(nameof(ResultadoSimulacion.CantidadEntregasHasta30Minutos), secuencial.CantidadEntregasHasta30Minutos, paralela.CantidadEntregasHasta30Minutos, diferencias);
        RegistrarSiDifiere(nameof(ResultadoSimulacion.CantidadEntregasSuperioresA45Minutos), secuencial.CantidadEntregasSuperioresA45Minutos, paralela.CantidadEntregasSuperioresA45Minutos, diferencias);
        RegistrarSiDifiere(nameof(ResultadoSimulacion.PromedioSegundos), secuencial.PromedioSegundos, paralela.PromedioSegundos, diferencias);
        RegistrarSiDifiere(nameof(ResultadoSimulacion.PorcentajeEntregasHasta30Minutos), secuencial.PorcentajeEntregasHasta30Minutos, paralela.PorcentajeEntregasHasta30Minutos, diferencias);
        RegistrarSiDifiere(nameof(ResultadoSimulacion.PorcentajeEntregasSuperioresA45Minutos), secuencial.PorcentajeEntregasSuperioresA45Minutos, paralela.PorcentajeEntregasSuperioresA45Minutos, diferencias);

        return new ResultadoValidacion(CantidadDeIndicadores, diferencias);
    }

    private static void RegistrarSiDifiere<T>(string nombreIndicador, T valorSecuencial, T valorParalelo, List<DiferenciaResultado> diferencias)
    {
        if (!EqualityComparer<T>.Default.Equals(valorSecuencial, valorParalelo))
        {
            diferencias.Add(new DiferenciaResultado(nombreIndicador, valorSecuencial, valorParalelo));
        }
    }
}
