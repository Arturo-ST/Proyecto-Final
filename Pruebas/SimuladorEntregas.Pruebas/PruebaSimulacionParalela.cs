using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba que la simulación paralela produce los mismos indicadores que la secuencial.
/// </summary>
public class PruebaSimulacionParalela
{
    [Fact]
    public void CeroEscenarios_NoTieneMinimoMaximoNiPromedio()
    {
        ResultadoSimulacion resultado = new SimulacionParalela().Ejecutar([]);

        Assert.Equal(0, resultado.CantidadEntregas);
        Assert.Equal(0L, resultado.SumaTotalSegundos);
        Assert.Null(resultado.TiempoMinimoSegundos);
        Assert.Null(resultado.TiempoMaximoSegundos);
        Assert.Null(resultado.PromedioSegundos);
        Assert.Null(resultado.PorcentajeEntregasHasta30Minutos);
        Assert.Null(resultado.PorcentajeEntregasSuperioresA45Minutos);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, resultado.TextoPromedioSegundos);
        CoincideConLaSecuencial([]);
    }

    [Fact]
    public void UnEscenario_ConservaSuTiempo()
    {
        Escenario escenario = Escenario.Crear(1, 0, 0, 0);

        ResultadoSimulacion resultado = new SimulacionParalela().Ejecutar([escenario]);

        Assert.Equal(1, resultado.CantidadEntregas);
        Assert.Equal(1500L, resultado.SumaTotalSegundos);
        Assert.Equal(1500, resultado.TiempoMinimoSegundos);
        Assert.Equal(1500, resultado.TiempoMaximoSegundos);
        Assert.Equal(1, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(0, resultado.CantidadEntregasSuperioresA45Minutos);
        CoincideConLaSecuencial([escenario]);
    }

    [Fact]
    public void SeisEscenarios_CoincidenConLaSecuencialYConLaTabla()
    {
        IReadOnlyList<Escenario> escenarios = CrearSeisEscenarios();

        ResultadoSimulacion resultado = new SimulacionParalela().Ejecutar(escenarios);

        Assert.Equal(6, resultado.CantidadEntregas);
        Assert.Equal(13920L, resultado.SumaTotalSegundos);
        Assert.Equal(1500, resultado.TiempoMinimoSegundos);
        Assert.Equal(3000, resultado.TiempoMaximoSegundos);
        Assert.Equal(2320d, resultado.PromedioSegundos);
        Assert.Equal("2320.00", resultado.TextoPromedioSegundos);
        Assert.Equal(2, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal("33.33%", resultado.TextoPorcentajeEntregasHasta30Minutos);
        Assert.Equal(2, resultado.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal("33.33%", resultado.TextoPorcentajeEntregasSuperioresA45Minutos);
        CoincideConLaSecuencial(escenarios);
    }

    [Fact]
    public void LimitesDe30Y45Minutos_CoincidenConLaSecuencial()
    {
        Escenario treinta = Escenario.Crear(1, 0, 59, 99);
        Escenario cuarentaYCinco = Escenario.Crear(2, 90, 99, 59);
        IReadOnlyList<Escenario> escenarios = [treinta, cuarentaYCinco];

        ResultadoSimulacion resultado = new SimulacionParalela().Ejecutar(escenarios);

        Assert.Equal(ResultadoSimulacion.LimiteEntregaRapidaSegundos, treinta.CalcularResultado().TiempoTotalSegundos);
        Assert.Equal(ResultadoSimulacion.LimiteEntregaDemoradaSegundos, cuarentaYCinco.CalcularResultado().TiempoTotalSegundos);
        Assert.Equal(2, resultado.CantidadEntregas);
        Assert.Equal(1, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(0, resultado.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(1800, resultado.TiempoMinimoSegundos);
        Assert.Equal(2700, resultado.TiempoMaximoSegundos);
        CoincideConLaSecuencial(escenarios);
    }

    [Fact]
    public void DiezMilEscenarios_CoincidenConLaSecuencial()
    {
        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(7).GenerarTodos(10_000);

        CoincideConLaSecuencial(escenarios);
    }

    [Fact]
    public void CienMilEscenarios_CoincidenConLaSecuencial()
    {
        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(8).GenerarTodos(100_000);

        CoincideConLaSecuencial(escenarios);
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

        ResultadoSimulacion resultado = new SimulacionParalela().Ejecutar(escenarios);

        Assert.Equal(cantidad, resultado.CantidadEntregas);
        Assert.Equal(3_000_000_000L, resultado.SumaTotalSegundos);
        Assert.True(resultado.SumaTotalSegundos > int.MaxValue);
        Assert.Equal(3000, resultado.TiempoMinimoSegundos);
        Assert.Equal(3000, resultado.TiempoMaximoSegundos);
        Assert.Equal(3000d, resultado.PromedioSegundos);
        Assert.Equal(0, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(cantidad, resultado.CantidadEntregasSuperioresA45Minutos);
        CoincideConLaSecuencial(escenarios);
    }

    [Fact]
    public void MismaLista_RepetirEjecucionProduceElMismoResultado()
    {
        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(21).GenerarTodos(500);
        var simulacion = new SimulacionParalela();

        ResultadoSimulacion primera = simulacion.Ejecutar(escenarios);
        ResultadoSimulacion segunda = simulacion.Ejecutar(escenarios);

        SonElMismoResultado(primera, segunda);
        CoincideConLaSecuencial(escenarios);
    }

    [Fact]
    public void SemillasDistintas_CoincidenConSuVersionSecuencial()
    {
        IReadOnlyList<Escenario> semillaTres = new GeneradorEscenarios(3).GenerarTodos(80);
        IReadOnlyList<Escenario> semillaNueve = new GeneradorEscenarios(9).GenerarTodos(80);

        ResultadoSimulacion paralelaTres = new SimulacionParalela().Ejecutar(semillaTres);
        ResultadoSimulacion paralelaNueve = new SimulacionParalela().Ejecutar(semillaNueve);

        CoincideConLaSecuencial(semillaTres);
        CoincideConLaSecuencial(semillaNueve);
        Assert.NotEqual(paralelaTres.SumaTotalSegundos, paralelaNueve.SumaTotalSegundos);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    public void GradoDeParalelismoValido_CoincideConLaSecuencial(int gradoMaximoParalelismo)
    {
        IReadOnlyList<Escenario> escenarios = CrearSeisEscenarios();

        ResultadoSimulacion resultado = new SimulacionParalela().Ejecutar(escenarios, gradoMaximoParalelismo);

        Assert.Equal(6, resultado.CantidadEntregas);
        Assert.Equal(13920L, resultado.SumaTotalSegundos);
        CoincideConLaSecuencial(escenarios, gradoMaximoParalelismo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    [InlineData(-100)]
    public void GradoDeParalelismoInvalido_SeRechaza(int gradoMaximoParalelismo)
    {
        IReadOnlyList<Escenario> escenarios = CrearSeisEscenarios();

        Assert.Throws<ArgumentOutOfRangeException>(() => new SimulacionParalela().Ejecutar(escenarios, gradoMaximoParalelismo));
    }

    [Fact]
    public void EjecucionesConcurrentes_NoCompartenEstado()
    {
        IReadOnlyList<Escenario> listaA = new GeneradorEscenarios(11).GenerarTodos(300);
        IReadOnlyList<Escenario> listaB = new GeneradorEscenarios(22).GenerarTodos(300);
        ResultadoSimulacion esperadaA = new SimulacionSecuencial().Ejecutar(listaA);
        ResultadoSimulacion esperadaB = new SimulacionSecuencial().Ejecutar(listaB);
        var simulacion = new SimulacionParalela();
        ResultadoSimulacion? obtenidaA = null;
        ResultadoSimulacion? obtenidaB = null;

        Parallel.Invoke(
            () => obtenidaA = simulacion.Ejecutar(listaA, 4),
            () => obtenidaB = simulacion.Ejecutar(listaB, 2));

        Assert.NotNull(obtenidaA);
        Assert.NotNull(obtenidaB);
        SonElMismoResultado(esperadaA, obtenidaA);
        SonElMismoResultado(esperadaB, obtenidaB);
        Assert.Equal(listaA.Count, obtenidaA.CantidadEntregas);
        Assert.Equal(listaB.Count, obtenidaB.CantidadEntregas);
    }

    [Fact]
    public void AcumuladoresVaciosYNoVacios_SeCombinanSinAlterarTotales()
    {
        var conDatos = new AcumuladorResultados();
        foreach (Escenario escenario in CrearSeisEscenarios())
        {
            conDatos.Agregar(escenario.CalcularResultado());
        }

        ResultadoSimulacion esperado = conDatos.CrearResultado();
        conDatos.Combinar(new AcumuladorResultados());

        var desdeVacio = new AcumuladorResultados();
        desdeVacio.Combinar(new AcumuladorResultados());
        desdeVacio.Combinar(conDatos);

        var dosVacios = new AcumuladorResultados();
        dosVacios.Combinar(new AcumuladorResultados());
        ResultadoSimulacion vacio = dosVacios.CrearResultado();

        SonElMismoResultado(esperado, conDatos.CrearResultado());
        SonElMismoResultado(esperado, desdeVacio.CrearResultado());
        Assert.Equal(0, vacio.CantidadEntregas);
        Assert.Equal(0L, vacio.SumaTotalSegundos);
        Assert.Null(vacio.PromedioSegundos);
        Assert.Null(vacio.TiempoMinimoSegundos);
        Assert.Null(vacio.TiempoMaximoSegundos);
    }

    private static void CoincideConLaSecuencial(IReadOnlyList<Escenario> escenarios, int gradoMaximoParalelismo = -1)
    {
        ResultadoSimulacion secuencial = new SimulacionSecuencial().Ejecutar(escenarios);
        ResultadoSimulacion paralela = new SimulacionParalela().Ejecutar(escenarios, gradoMaximoParalelismo);

        SonElMismoResultado(secuencial, paralela);
        Assert.Equal(escenarios.Count, paralela.CantidadEntregas);
        Assert.Equal(escenarios.Count, secuencial.CantidadEntregas);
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
}
