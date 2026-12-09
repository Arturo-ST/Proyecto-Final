using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba los indicadores de la simulación secuencial con escenarios construidos de antemano.
/// </summary>
public class PruebaSimulacionSecuencial
{
    [Fact]
    public void SeisEscenarios_ProducenLosIndicadoresEsperados()
    {
        IReadOnlyList<Escenario> escenarios = CrearSeisEscenarios();

        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar(escenarios);

        Assert.Equal(6, resultado.CantidadEntregas);
        Assert.Equal(13920L, resultado.SumaTotalSegundos);
        Assert.Equal(1500, resultado.TiempoMinimoSegundos);
        Assert.Equal(3000, resultado.TiempoMaximoSegundos);
        Assert.Equal(2320d, resultado.PromedioSegundos);
        Assert.Equal("2320.00", resultado.TextoPromedioSegundos);
        Assert.Equal(38, resultado.MinutosPromedio);
        Assert.Equal(40, resultado.SegundosRestantesPromedio);
        Assert.Equal("38 minutos y 40 segundos", resultado.TextoDuracionPromedio);
        Assert.Equal(2, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(2d / 6d * 100d, resultado.PorcentajeEntregasHasta30Minutos);
        Assert.Equal("33.33%", resultado.TextoPorcentajeEntregasHasta30Minutos);
        Assert.Equal(2, resultado.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(2d / 6d * 100d, resultado.PorcentajeEntregasSuperioresA45Minutos);
        Assert.Equal("33.33%", resultado.TextoPorcentajeEntregasSuperioresA45Minutos);
    }

    [Fact]
    public void CeroEscenarios_NoTieneMinimoMaximoNiPromedio()
    {
        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar([]);

        Assert.Equal(0, resultado.CantidadEntregas);
        Assert.Equal(0L, resultado.SumaTotalSegundos);
        Assert.Equal(0, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(0, resultado.CantidadEntregasSuperioresA45Minutos);
        Assert.Null(resultado.TiempoMinimoSegundos);
        Assert.Null(resultado.TiempoMaximoSegundos);
        Assert.Null(resultado.PromedioSegundos);
        Assert.Null(resultado.PorcentajeEntregasHasta30Minutos);
        Assert.Null(resultado.PorcentajeEntregasSuperioresA45Minutos);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, resultado.TextoTiempoMinimoSegundos);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, resultado.TextoTiempoMaximoSegundos);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, resultado.TextoPromedioSegundos);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, resultado.TextoDuracionPromedio);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, resultado.TextoPorcentajeEntregasHasta30Minutos);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, resultado.TextoPorcentajeEntregasSuperioresA45Minutos);
    }

    [Fact]
    public void UnEscenario_ConservaSuTiempo()
    {
        Escenario escenario = Escenario.Crear(1, 0, 0, 0);
        Assert.Equal(25 * Tramo.SegundosPorMinuto, escenario.CalcularResultado().TiempoTotalSegundos);

        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar([escenario]);

        Assert.Equal(1, resultado.CantidadEntregas);
        Assert.Equal(1500L, resultado.SumaTotalSegundos);
        Assert.Equal(1500, resultado.TiempoMinimoSegundos);
        Assert.Equal(1500, resultado.TiempoMaximoSegundos);
        Assert.Equal(1500d, resultado.PromedioSegundos);
        Assert.Equal("1500.00", resultado.TextoPromedioSegundos);
        Assert.Equal(1, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(0, resultado.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal("100.00%", resultado.TextoPorcentajeEntregasHasta30Minutos);
        Assert.Equal("0.00%", resultado.TextoPorcentajeEntregasSuperioresA45Minutos);
    }

    [Fact]
    public void TreintaMinutosExactos_CuentaComoEntregaRapida()
    {
        Escenario escenario = Escenario.Crear(1, 0, 59, 99);
        Assert.Equal(ResultadoSimulacion.LimiteEntregaRapidaSegundos, escenario.CalcularResultado().TiempoTotalSegundos);

        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar([escenario]);

        Assert.Equal(1, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(0, resultado.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(1800, resultado.TiempoMinimoSegundos);
        Assert.Equal(1800, resultado.TiempoMaximoSegundos);
    }

    [Fact]
    public void CuarentaYCincoMinutosExactos_NoCuentaComoDemorada()
    {
        Escenario escenario = Escenario.Crear(1, 90, 99, 59);
        Assert.Equal(ResultadoSimulacion.LimiteEntregaDemoradaSegundos, escenario.CalcularResultado().TiempoTotalSegundos);

        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar([escenario]);

        Assert.Equal(2700, resultado.TiempoMinimoSegundos);
        Assert.Equal(2700, resultado.TiempoMaximoSegundos);
        Assert.Equal(0, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(0, resultado.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal("0.00%", resultado.TextoPorcentajeEntregasSuperioresA45Minutos);
    }

    [Fact]
    public void SuperiorA45Minutos_CuentaComoDemorada()
    {
        Escenario escenario = Escenario.Crear(1, 89, 90, 99);
        int tiempoSegundos = escenario.CalcularResultado().TiempoTotalSegundos;

        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar([escenario]);

        Assert.Equal(46 * Tramo.SegundosPorMinuto, tiempoSegundos);
        Assert.True(tiempoSegundos > ResultadoSimulacion.LimiteEntregaDemoradaSegundos);
        Assert.Equal(0, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(1, resultado.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(2760, resultado.TiempoMinimoSegundos);
        Assert.Equal(2760, resultado.TiempoMaximoSegundos);
    }

    [Fact]
    public void UnMillonDeEntregasDe3000Segundos_LaSumaCabeEnLong()
    {
        const int cantidad = 1_000_000;
        var escenarios = new List<Escenario>(cantidad);

        for (int identificador = 1; identificador <= cantidad; identificador++)
        {
            escenarios.Add(Escenario.Crear(identificador, 99, 99, 99));
        }

        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar(escenarios);

        Assert.Equal(cantidad, resultado.CantidadEntregas);
        Assert.Equal(3_000_000_000L, resultado.SumaTotalSegundos);
        Assert.True(resultado.SumaTotalSegundos > int.MaxValue);
        Assert.Equal(3000, resultado.TiempoMinimoSegundos);
        Assert.Equal(3000, resultado.TiempoMaximoSegundos);
        Assert.Equal(3000d, resultado.PromedioSegundos);
        Assert.Equal(0, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(cantidad, resultado.CantidadEntregasSuperioresA45Minutos);
    }

    [Fact]
    public void SemillaFija_ProduceElMismoResultadoAlRegenerarEscenarios()
    {
        const int semilla = 1234;
        IReadOnlyList<Escenario> primeraTanda = new GeneradorEscenarios(semilla).GenerarTodos(30);
        IReadOnlyList<Escenario> segundaTanda = new GeneradorEscenarios(semilla).GenerarTodos(30);

        var simulacion = new SimulacionSecuencial();
        ResultadoSimulacion primera = simulacion.Ejecutar(primeraTanda);
        ResultadoSimulacion segunda = simulacion.Ejecutar(segundaTanda);

        SonElMismoResultado(primera, segunda);
        Assert.Equal(30, primera.CantidadEntregas);
    }

    [Fact]
    public void MismaLista_RepetirEjecucionProduceElMismoResultado()
    {
        IReadOnlyList<Escenario> escenarios = CrearSeisEscenarios();
        var simulacion = new SimulacionSecuencial();

        ResultadoSimulacion primera = simulacion.Ejecutar(escenarios);
        ResultadoSimulacion segunda = simulacion.Ejecutar(escenarios);

        SonElMismoResultado(primera, segunda);
        Assert.Equal(25 * Tramo.SegundosPorMinuto, escenarios[0].CalcularResultado().TiempoTotalSegundos);
    }

    [Fact]
    public void AcumuladoresParciales_SeCombinanComoElRecorridoCompleto()
    {
        IReadOnlyList<Escenario> escenarios = CrearSeisEscenarios();
        ResultadoSimulacion completo = new SimulacionSecuencial().Ejecutar(escenarios);

        var primeraParte = new AcumuladorResultados();
        var segundaParte = new AcumuladorResultados();

        for (int indice = 0; indice < 4; indice++)
        {
            primeraParte.Agregar(escenarios[indice].CalcularResultado());
        }

        for (int indice = 4; indice < escenarios.Count; indice++)
        {
            segundaParte.Agregar(escenarios[indice].CalcularResultado());
        }

        primeraParte.Combinar(segundaParte);

        SonElMismoResultado(completo, primeraParte.CrearResultado());
    }

    private static IReadOnlyList<Escenario> CrearSeisEscenarios()
    {
        Escenario[] escenarios =
        [
            Escenario.Crear(1, 59, 0, 59),
            Escenario.Crear(2, 0, 59, 99),
            Escenario.Crear(3, 0, 60, 90),
            Escenario.Crear(4, 90, 99, 59),
            Escenario.Crear(5, 89, 90, 99),
            Escenario.Crear(6, 90, 99, 90)
        ];

        int[] minutos = [25, 30, 36, 45, 46, 50];

        for (int indice = 0; indice < escenarios.Length; indice++)
        {
            Assert.Equal(minutos[indice] * Tramo.SegundosPorMinuto, escenarios[indice].CalcularResultado().TiempoTotalSegundos);
        }

        return escenarios;
    }

    private static void SonElMismoResultado(ResultadoSimulacion esperado, ResultadoSimulacion obtenido)
    {
        Assert.Equal(esperado.CantidadEntregas, obtenido.CantidadEntregas);
        Assert.Equal(esperado.SumaTotalSegundos, obtenido.SumaTotalSegundos);
        Assert.Equal(esperado.TiempoMinimoSegundos, obtenido.TiempoMinimoSegundos);
        Assert.Equal(esperado.TiempoMaximoSegundos, obtenido.TiempoMaximoSegundos);
        Assert.Equal(esperado.CantidadEntregasHasta30Minutos, obtenido.CantidadEntregasHasta30Minutos);
        Assert.Equal(esperado.CantidadEntregasSuperioresA45Minutos, obtenido.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(esperado.PromedioSegundos, obtenido.PromedioSegundos);
        Assert.Equal(esperado.PorcentajeEntregasHasta30Minutos, obtenido.PorcentajeEntregasHasta30Minutos);
        Assert.Equal(esperado.PorcentajeEntregasSuperioresA45Minutos, obtenido.PorcentajeEntregasSuperioresA45Minutos);
    }
}
