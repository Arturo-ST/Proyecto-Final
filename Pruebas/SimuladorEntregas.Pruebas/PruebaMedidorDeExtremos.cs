using SimuladorEntregas.Mediciones;
using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba planes inválidos y que una discrepancia del medidor no se publique como comparación aprobada.
/// El delegado sustituye el resultado. No modifica SimulacionSecuencial ni SimulacionParalela.
/// </summary>
public class PruebaMedidorDeExtremos
{
    [Fact]
    public void EficienciaNominalSuperiorA100_QuedaEnElResultado()
    {
        ResultadoMedicion resultado = ResultadoMedicion.Crear(
            1,
            ConfiguracionMedicion.Paralela(1),
            new EstadisticasMedicion([50]),
            medianaSecuencial: 200,
            validacionAprobada: true,
            diferencias: null);

        Assert.Equal(4d, resultado.Speedup);
        Assert.Equal(400d, resultado.EficienciaNominal);
    }

    [Fact]
    public void MedianaSecuencialNoFinita_SeRechaza()
    {
        EstadisticasMedicion estadisticas = new([1]);
        ConfiguracionMedicion paralela = ConfiguracionMedicion.Paralela(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => ResultadoMedicion.Crear(1, paralela, estadisticas, double.NaN, true, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => ResultadoMedicion.Crear(1, paralela, estadisticas, double.PositiveInfinity, true, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => ResultadoMedicion.Crear(1, paralela, estadisticas, double.NegativeInfinity, true, null));
    }

    [Fact]
    public void PlanesYCantidadesInvalidas_SeRechazan()
    {
        var medidor = new MedidorRendimiento();
        ConfiguracionMedicion[] sinSecuencial = [ConfiguracionMedicion.Paralela(1)];
        ConfiguracionMedicion[] dosSecuenciales = [ConfiguracionMedicion.Secuencial(), ConfiguracionMedicion.Secuencial()];

        Assert.Throws<ArgumentException>(() => medidor.Medir([], capturarEntorno: false));
        Assert.Throws<ArgumentOutOfRangeException>(() => medidor.Medir([1], repeticiones: 0, capturarEntorno: false));
        Assert.Throws<ArgumentOutOfRangeException>(() => medidor.Medir([-1], capturarEntorno: false));
        Assert.Throws<ArgumentException>(() => medidor.Medir([1], configuraciones: [], capturarEntorno: false));
        Assert.Throws<ArgumentException>(() => medidor.Medir([1], configuraciones: sinSecuencial, capturarEntorno: false));
        Assert.Throws<ArgumentException>(() => medidor.Medir([1], configuraciones: dosSecuenciales, capturarEntorno: false));
    }

    [Fact]
    public void DosConfiguracionesParalelasDelMismoGrado_SeMidenPorSeparado()
    {
        var plan = new[]
        {
            ConfiguracionMedicion.Secuencial(),
            ConfiguracionMedicion.Paralela(2),
            ConfiguracionMedicion.Paralela(2)
        };

        ResultadoExperimento experimento = new MedidorRendimiento().Medir(
            [4],
            repeticiones: 1,
            configuraciones: plan,
            capturarEntorno: false);

        Assert.True(experimento.ValidacionAprobada);
        Assert.Equal(3, experimento.Mediciones.Count);
        Assert.Equal(2, experimento.Mediciones.Count(medicion => medicion.Configuracion.GradoMaximoParalelismo == 2));
        Assert.All(experimento.Mediciones, medicion => Assert.Equal(1, medicion.Estadisticas.Cantidad));
        Assert.NotSame(experimento.Mediciones[1].Configuracion, experimento.Mediciones[2].Configuracion);
    }

    [Fact]
    public void MismaInstanciaRepetida_AcumulaMuestrasPorPosicion()
    {
        ConfiguracionMedicion paralela = ConfiguracionMedicion.Paralela(2);
        var plan = new[]
        {
            ConfiguracionMedicion.Secuencial(),
            paralela,
            paralela
        };
        var tiempos = new Queue<double>([1, 2, 3, 4, 5, 6]);

        ResultadoExperimento experimento = new MedidorRendimiento().Medir(
            [4],
            repeticiones: 2,
            configuraciones: plan,
            duracionControlada: () => tiempos.Dequeue(),
            capturarEntorno: false);

        Assert.True(experimento.ValidacionAprobada);
        Assert.Empty(tiempos);
        Assert.Equal(3, experimento.Mediciones.Count);
        Assert.Same(paralela, experimento.Mediciones[1].Configuracion);
        Assert.Same(paralela, experimento.Mediciones[2].Configuracion);
        Assert.Equal([1d, 6d], experimento.Mediciones[0].Estadisticas.Mediciones);
        Assert.Equal([2d, 4d], experimento.Mediciones[1].Estadisticas.Mediciones);
        Assert.Equal([3d, 5d], experimento.Mediciones[2].Estadisticas.Mediciones);
    }

    [Fact]
    public void PlanConConfiguracionNula_SeRechazaAntesDeMedir()
    {
        bool medido = false;
        ConfiguracionMedicion[] plan = [ConfiguracionMedicion.Secuencial(), null!];

        ArgumentException excepcion = Assert.Throws<ArgumentException>(() => new MedidorRendimiento().Medir(
            [4],
            configuraciones: plan,
            capturarEntorno: false,
            ejecutarControlado: (_, _) =>
            {
                medido = true;
                throw new InvalidOperationException("No debía medir.");
            }));

        Assert.False(medido);
        Assert.Equal("configuraciones", excepcion.ParamName);
        Assert.Contains("nulas", excepcion.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void DiscrepanciaEnElCalentamiento_NoPublicaComparacionAprobada()
    {
        ResultadoExperimento experimento = MedirConFallo(fallarEnLaPrimeraLlamadaParalela: true);

        Assert.False(experimento.ValidacionAprobada);
        Assert.Empty(experimento.Mediciones);
        FalloValidacion fallo = Assert.Single(experimento.Fallos);
        Assert.Equal("Calentamiento", fallo.Momento);
        Assert.Null(fallo.Repeticion);
        Assert.NotEmpty(fallo.Diferencias);
        Assert.DoesNotContain(experimento.Mediciones, medicion => medicion.ValidacionAprobada && medicion.Speedup is not null);
    }

    [Fact]
    public void DiscrepanciaEnUnaRepeticionMedida_NoPublicaComparacionAprobada()
    {
        ResultadoExperimento experimento = MedirConFallo(fallarEnLaPrimeraLlamadaParalela: false);

        Assert.False(experimento.ValidacionAprobada);
        Assert.Empty(experimento.Mediciones);
        FalloValidacion fallo = Assert.Single(experimento.Fallos);
        Assert.Equal("Medición", fallo.Momento);
        Assert.Equal(1, fallo.Repeticion);
        Assert.Contains(fallo.Diferencias, diferencia => diferencia.NombreIndicador == nameof(ResultadoSimulacion.CantidadEntregas));
        Assert.DoesNotContain(experimento.Mediciones, medicion => medicion.Speedup is not null || medicion.EficienciaNominal is not null);
    }

    private static ResultadoExperimento MedirConFallo(bool fallarEnLaPrimeraLlamadaParalela)
    {
        int llamadasParalelas = 0;
        var plan = new[]
        {
            ConfiguracionMedicion.Secuencial(),
            ConfiguracionMedicion.Paralela(1)
        };

        return new MedidorRendimiento().Medir(
            [4],
            repeticiones: 2,
            configuraciones: plan,
            capturarEntorno: false,
            ejecutarControlado: (configuracion, escenarios) =>
            {
                ResultadoSimulacion real = configuracion.EsSecuencial
                    ? new SimulacionSecuencial().Ejecutar(escenarios)
                    : new SimulacionParalela().Ejecutar(escenarios, configuracion.GradoMaximoParalelismo!.Value);

                if (configuracion.EsSecuencial)
                {
                    return real;
                }

                llamadasParalelas++;
                bool fallar = fallarEnLaPrimeraLlamadaParalela ? llamadasParalelas == 1 : llamadasParalelas > 1;
                return fallar
                    ? new ResultadoSimulacion(0, 0, null, null, 0, 0)
                    : real;
            });
    }
}
