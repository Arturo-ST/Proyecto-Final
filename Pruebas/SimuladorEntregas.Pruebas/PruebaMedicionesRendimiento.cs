using SimuladorEntregas.Mediciones;
using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba las estadísticas, el speedup y la integración del medidor.
/// Ninguna prueba exige que la versión paralela sea más rápida ni fija un límite de milisegundos.
/// </summary>
public class PruebaMedicionesRendimiento
{
    [Fact]
    public void MedianaDeCincoValores_TomaElCentral()
    {
        var estadisticas = new EstadisticasMedicion([9, 1, 5, 3, 7]);

        Assert.Equal(5, estadisticas.Mediana);
        Assert.Equal(5, estadisticas.Cantidad);
    }

    [Fact]
    public void MedianaDeCantidadPar_PromediaLosDosCentrales()
    {
        var estadisticas = new EstadisticasMedicion([4, 1, 3, 2]);

        Assert.Equal(2.5, estadisticas.Mediana);
    }

    [Fact]
    public void MedianaDeUnSoloValor_EsEseValor()
    {
        var estadisticas = new EstadisticasMedicion([8]);

        Assert.Equal(8, estadisticas.Mediana);
    }

    [Fact]
    public void ValoresDesordenados_ConservanElOrdenYCalculanLaMediana()
    {
        var estadisticas = new EstadisticasMedicion([10, 1, 4, 2, 3]);

        Assert.Equal(10, estadisticas.Mediciones[0]);
        Assert.Equal(3, estadisticas.Mediciones[4]);
        Assert.Equal(3, estadisticas.Mediana);
    }

    [Fact]
    public void PromedioMinimoYMaximo_UsanLosValoresOriginales()
    {
        var estadisticas = new EstadisticasMedicion([4, 1, 3]);

        Assert.Equal(1, estadisticas.Minimo);
        Assert.Equal(4, estadisticas.Maximo);
        Assert.Equal(8d / 3d, estadisticas.Promedio);
    }

    [Fact]
    public void ColeccionVacia_SeRechaza()
    {
        Assert.Throws<ArgumentException>(() => new EstadisticasMedicion([]));
        Assert.Throws<ArgumentNullException>(() => new EstadisticasMedicion(null!));
    }

    [Fact]
    public void TiempoNegativo_SeRechaza()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new EstadisticasMedicion([1, -0.1, 2]));
    }

    [Fact]
    public void NanEInfinitos_SeRechazan()
    {
        Assert.Throws<ArgumentException>(() => new EstadisticasMedicion([double.NaN]));
        Assert.Throws<ArgumentException>(() => new EstadisticasMedicion([double.PositiveInfinity]));
        Assert.Throws<ArgumentException>(() => new EstadisticasMedicion([double.NegativeInfinity]));
    }

    [Fact]
    public void Mediciones_NoPuedenModificarseDesdeFuera()
    {
        var origen = new List<double> { 1, 2, 3 };
        var estadisticas = new EstadisticasMedicion(origen);

        origen.Clear();
        origen.Add(99);

        Assert.Equal(3, estadisticas.Cantidad);
        Assert.Equal(1, estadisticas.Mediciones[0]);
        Assert.Equal(2, estadisticas.Mediana);

        var comoLista = Assert.IsAssignableFrom<IList<double>>(estadisticas.Mediciones);
        Assert.True(comoLista.IsReadOnly);
        Assert.Throws<NotSupportedException>(() => comoLista.Add(4));
    }

    [Fact]
    public void SpeedupSuperiorAUno_IndicaQueLaParalelaEsMasRapida()
    {
        ResultadoMedicion resultado = Comparar(100, 40, grado: 4);

        Assert.Equal(2.5, resultado.Speedup);
        Assert.True(resultado.ValidacionAprobada);
    }

    [Fact]
    public void SpeedupIgualAUno_IndicaElMismoRendimiento()
    {
        ResultadoMedicion resultado = Comparar(50, 50, grado: 2);

        Assert.Equal(1, resultado.Speedup);
    }

    [Fact]
    public void SpeedupInferiorAUno_IndicaQueLaParalelaEsMasLenta()
    {
        ResultadoMedicion resultado = Comparar(40, 100, grado: 2);

        Assert.Equal(0.4, resultado.Speedup);
    }

    [Fact]
    public void EficienciaNominal_DivideElSpeedupEntreElGradoConfigurado()
    {
        ResultadoMedicion resultado = Comparar(100, 40, grado: 4);

        Assert.Equal(62.5, resultado.EficienciaNominal);
        Assert.Equal(200, ResultadoMedicion.CalcularEficienciaNominal(8, 4));
    }

    [Fact]
    public void EficienciaDelGradoPredeterminado_NoEsAplicable()
    {
        ResultadoMedicion resultado = Comparar(100, 50, grado: -1);

        Assert.Equal(2, resultado.Speedup);
        Assert.Null(resultado.EficienciaNominal);
    }

    [Fact]
    public void ReduccionPorcentualPositiva_CuentaElTiempoAhorrado()
    {
        ResultadoMedicion resultado = Comparar(100, 40, grado: 2);

        Assert.Equal(60, resultado.ReduccionPorcentual);
    }

    [Fact]
    public void ReduccionPorcentualNegativa_IndicaQueLaParalelaTardoMas()
    {
        ResultadoMedicion resultado = Comparar(40, 100, grado: 2);

        Assert.Equal(-150, resultado.ReduccionPorcentual);
    }

    [Fact]
    public void DenominadorCero_DejaElIndicadorComoNoAplicable()
    {
        Assert.Null(ResultadoMedicion.CalcularSpeedup(10, 0));
        Assert.Null(ResultadoMedicion.CalcularReduccionPorcentual(0, 5));
        Assert.Null(ResultadoMedicion.CalcularEficienciaNominal(null, 4));

        ResultadoMedicion sinSpeedup = Comparar(10, 0, grado: 2);
        ResultadoMedicion sinReduccion = Comparar(0, 5, grado: 2);

        Assert.Null(sinSpeedup.Speedup);
        Assert.Null(sinSpeedup.EficienciaNominal);
        Assert.Null(sinReduccion.ReduccionPorcentual);
    }

    [Fact]
    public void ValidacionFallida_NoPublicaElSpeedup()
    {
        ResultadoMedicion resultado = ResultadoMedicion.Crear(
            2,
            ConfiguracionMedicion.Paralela(2),
            new EstadisticasMedicion([40]),
            medianaSecuencial: 100,
            validacionAprobada: false,
            diferencias: [new DiferenciaResultado(nameof(ResultadoSimulacion.CantidadEntregas), 2, 1)]);

        Assert.False(resultado.ValidacionAprobada);
        Assert.Null(resultado.Speedup);
        Assert.Null(resultado.EficienciaNominal);
        Assert.Null(resultado.ReduccionPorcentual);
        Assert.Equal(nameof(ResultadoSimulacion.CantidadEntregas), Assert.Single(resultado.Diferencias).NombreIndicador);
    }

    [Fact]
    public void ConfiguracionesInvalidas_SeRechazan()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ConfiguracionMedicion.Paralela(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => ConfiguracionMedicion.Paralela(-2));
        Assert.Throws<ArgumentOutOfRangeException>(() => ConfiguracionMedicion.CrearPlan(0));
    }

    [Theory]
    [InlineData(8, 6)]
    [InlineData(4, 5)]
    [InlineData(6, 6)]
    [InlineData(12, 7)]
    public void Plan_EvitaGradosDuplicados(int procesadores, int cantidadEsperada)
    {
        IReadOnlyList<ConfiguracionMedicion> plan = ConfiguracionMedicion.CrearPlan(procesadores);

        Assert.Equal(cantidadEsperada, plan.Count);
        Assert.Single(plan, configuracion => configuracion.EsSecuencial);
        Assert.Single(plan, configuracion => configuracion.GradoMaximoParalelismo == -1);
        Assert.Single(plan, configuracion => configuracion.GradoMaximoParalelismo == procesadores);
        Assert.Equal(procesadores >= 8, plan.Any(configuracion => configuracion.GradoMaximoParalelismo == 8));
    }

    [Fact]
    public void Medidor_ConEscenariosPequenos_ValidaYRepiteLoPedido()
    {
        var plan = new[]
        {
            ConfiguracionMedicion.Secuencial(),
            ConfiguracionMedicion.Paralela(1),
            ConfiguracionMedicion.Paralela(-1)
        };

        ResultadoExperimento experimento = new MedidorRendimiento().Medir(
            [40],
            repeticiones: 2,
            configuraciones: plan,
            capturarEntorno: false);

        Assert.True(experimento.ValidacionAprobada);
        Assert.Empty(experimento.Fallos);
        Assert.Equal(3, experimento.Mediciones.Count);
        Assert.All(experimento.Mediciones, medicion =>
        {
            Assert.True(medicion.ValidacionAprobada);
            Assert.Empty(medicion.Diferencias);
            Assert.Equal(40, medicion.CantidadEntregas);
            Assert.Equal(2, medicion.Estadisticas.Cantidad);
            Assert.All(medicion.Estadisticas.Mediciones, tiempo => Assert.True(tiempo >= 0 && double.IsFinite(tiempo)));
        });

        ResultadoMedicion predeterminada = experimento.Mediciones.Single(medicion => medicion.Configuracion.GradoMaximoParalelismo == -1);
        Assert.Null(predeterminada.EficienciaNominal);
        ResultadoMedicion gradoUno = experimento.Mediciones.Single(medicion => medicion.Configuracion.GradoMaximoParalelismo == 1);
        Assert.Equal(ResultadoMedicion.CalcularEficienciaNominal(gradoUno.Speedup, 1), gradoUno.EficienciaNominal);
    }

    [Fact]
    public void Calentamiento_QuedaFueraDeLasCincoMediciones()
    {
        var tiempos = new Queue<double>([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]);
        var plan = new[]
        {
            ConfiguracionMedicion.Secuencial(),
            ConfiguracionMedicion.Paralela(2)
        };

        ResultadoExperimento experimento = new MedidorRendimiento().Medir(
            [4],
            repeticiones: 5,
            configuraciones: plan,
            duracionControlada: () => tiempos.Dequeue(),
            capturarEntorno: false);

        Assert.True(experimento.ValidacionAprobada);
        Assert.Empty(tiempos);

        ResultadoMedicion secuencial = experimento.Mediciones.Single(medicion => medicion.Configuracion.EsSecuencial);
        ResultadoMedicion paralela = experimento.Mediciones.Single(medicion => medicion.Configuracion.GradoMaximoParalelismo == 2);

        Assert.Equal([1d, 4, 5, 8, 9], secuencial.Estadisticas.Mediciones);
        Assert.Equal([2d, 3, 6, 7, 10], paralela.Estadisticas.Mediciones);
        Assert.Equal(5, secuencial.Estadisticas.Cantidad);
        Assert.Equal(5, paralela.Estadisticas.Cantidad);
        Assert.Equal(5, secuencial.Estadisticas.Mediana);
        Assert.Equal(6, paralela.Estadisticas.Mediana);
        Assert.Equal(5d / 6d, paralela.Speedup);
        Assert.Equal(-20, paralela.ReduccionPorcentual);
        Assert.Null(secuencial.Speedup);
        Assert.Null(secuencial.EficienciaNominal);
        Assert.Null(secuencial.ReduccionPorcentual);
    }

    private static ResultadoMedicion Comparar(double medianaSecuencial, double medianaParalela, int grado)
    {
        return ResultadoMedicion.Crear(
            1,
            ConfiguracionMedicion.Paralela(grado),
            new EstadisticasMedicion([medianaParalela]),
            medianaSecuencial,
            validacionAprobada: true,
            diferencias: null);
    }
}
