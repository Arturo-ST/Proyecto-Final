using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Separa los indicadores que pueden diferir solos de los que el modelo calcula juntos.
/// El promedio sale de la suma y la cantidad. Cada porcentaje sale de su conteo y de la cantidad.
/// Esos pares no pueden cambiar uno sin el otro si ambos resultados se construyen con las mismas reglas.
/// </summary>
public class PruebaIndicadoresRelacionados
{
    private readonly ValidadorResultados _validador = new();

    [Fact]
    public void SoloElMaximo_CuandoLaSumaYLaClasificacionSeConservan()
    {
        ResultadoSimulacion secuencial = Acumular(2000, 2100, 2600);
        ResultadoSimulacion paralela = Acumular(2000, 2200, 2500);

        Assert.Equal(secuencial.SumaTotalSegundos, paralela.SumaTotalSegundos);
        Assert.Equal(secuencial.PromedioSegundos, paralela.PromedioSegundos);
        Assert.Equal(6700L, secuencial.SumaTotalSegundos);
        Assert.Equal(2000, secuencial.TiempoMinimoSegundos);
        Assert.Equal(2600, secuencial.TiempoMaximoSegundos);
        Assert.Equal(2500, paralela.TiempoMaximoSegundos);

        DiferenciaResultado diferencia = Assert.Single(_validador.Comparar(secuencial, paralela).Diferencias);
        Assert.Equal(nameof(ResultadoSimulacion.TiempoMaximoSegundos), diferencia.NombreIndicador);
        Assert.Equal(2600, diferencia.ValorSecuencial);
        Assert.Equal(2500, diferencia.ValorParalelo);
    }

    [Fact]
    public void ConteoRapido_ArrastraSoloSuPorcentaje()
    {
        ResultadoSimulacion secuencial = Crear(2, 4000, 2000, 2000, rapidas: 0, demoradas: 0);
        ResultadoSimulacion paralela = Crear(2, 4000, 2000, 2000, rapidas: 1, demoradas: 0);

        string[] nombres = Nombres(_validador.Comparar(secuencial, paralela));

        Assert.Equal(
            [
                nameof(ResultadoSimulacion.CantidadEntregasHasta30Minutos),
                nameof(ResultadoSimulacion.PorcentajeEntregasHasta30Minutos)
            ],
            nombres);
    }

    [Fact]
    public void ConteoDemorado_ArrastraSoloSuPorcentaje()
    {
        ResultadoSimulacion secuencial = Crear(2, 5600, 2700, 2900, rapidas: 0, demoradas: 1);
        ResultadoSimulacion paralela = Crear(2, 5600, 2700, 2900, rapidas: 0, demoradas: 0);

        string[] nombres = Nombres(_validador.Comparar(secuencial, paralela));

        Assert.Equal(
            [
                nameof(ResultadoSimulacion.CantidadEntregasSuperioresA45Minutos),
                nameof(ResultadoSimulacion.PorcentajeEntregasSuperioresA45Minutos)
            ],
            nombres);
    }

    [Fact]
    public void Suma_ArrastraSoloElPromedio()
    {
        ResultadoSimulacion secuencial = Crear(2, 4000, 2000, 2000, rapidas: 0, demoradas: 0);
        ResultadoSimulacion paralela = Crear(2, 4200, 2000, 2000, rapidas: 0, demoradas: 0);

        string[] nombres = Nombres(_validador.Comparar(secuencial, paralela));

        Assert.Equal(
            [
                nameof(ResultadoSimulacion.SumaTotalSegundos),
                nameof(ResultadoSimulacion.PromedioSegundos)
            ],
            nombres);
        Assert.Equal(2000d, secuencial.PromedioSegundos);
        Assert.Equal(2100d, paralela.PromedioSegundos);
    }

    [Fact]
    public void Cantidad_ArrastraPromedioYPorcentajes()
    {
        ResultadoSimulacion secuencial = Crear(2, 4000, 2000, 2000, rapidas: 1, demoradas: 0);
        ResultadoSimulacion paralela = Crear(4, 4000, 2000, 2000, rapidas: 1, demoradas: 0);

        string[] nombres = Nombres(_validador.Comparar(secuencial, paralela));

        Assert.Equal(
            [
                nameof(ResultadoSimulacion.CantidadEntregas),
                nameof(ResultadoSimulacion.PromedioSegundos),
                nameof(ResultadoSimulacion.PorcentajeEntregasHasta30Minutos)
            ],
            nombres);
        Assert.Equal(2000d, secuencial.PromedioSegundos);
        Assert.Equal(1000d, paralela.PromedioSegundos);
        Assert.Equal(50d, secuencial.PorcentajeEntregasHasta30Minutos);
        Assert.Equal(25d, paralela.PorcentajeEntregasHasta30Minutos);
        Assert.Equal(0d, secuencial.PorcentajeEntregasSuperioresA45Minutos);
        Assert.Equal(0d, paralela.PorcentajeEntregasSuperioresA45Minutos);
    }

    private static ResultadoSimulacion Acumular(params int[] tiempos)
    {
        var acumulador = new AcumuladorResultados();
        for (int indice = 0; indice < tiempos.Length; indice++)
        {
            acumulador.Agregar(new ResultadoEntrega(indice + 1, tiempos[indice], 0, 0));
        }

        return acumulador.CrearResultado();
    }

    private static ResultadoSimulacion Crear(int cantidad, long suma, int minimo, int maximo, int rapidas, int demoradas)
    {
        return new ResultadoSimulacion(cantidad, suma, minimo, maximo, rapidas, demoradas);
    }

    private static string[] Nombres(ResultadoValidacion validacion)
    {
        return validacion.Diferencias.Select(diferencia => diferencia.NombreIndicador).ToArray();
    }
}
