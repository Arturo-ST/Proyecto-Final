using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba la equivalencia de indicadores y, con una lista instrumentada, el acceso a cada posición.
/// Esa lista solo existe en las pruebas: el conteo de accesos no forma parte de las simulaciones.
/// </summary>
public class PruebaValidadorResultados
{
    private const int SemillaDeReferencia = 2026;

    private readonly ValidadorResultados _validador = new();

    [Fact]
    public void SeisEscenarios_CoincidenEnLosNueveIndicadores()
    {
        IReadOnlyList<Escenario> escenarios = CrearSeisEscenarios();
        ResultadoSimulacion secuencial = new SimulacionSecuencial().Ejecutar(escenarios);
        ResultadoSimulacion paralela = new SimulacionParalela().Ejecutar(escenarios);

        Assert.Equal(6, secuencial.CantidadEntregas);
        Assert.Equal(13920L, secuencial.SumaTotalSegundos);
        Assert.Equal(1500, secuencial.TiempoMinimoSegundos);
        Assert.Equal(3000, secuencial.TiempoMaximoSegundos);
        Assert.Equal(2320d, secuencial.PromedioSegundos);
        Assert.Equal(2, secuencial.CantidadEntregasHasta30Minutos);
        Assert.Equal("33.33%", secuencial.TextoPorcentajeEntregasHasta30Minutos);
        Assert.Equal(2, secuencial.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal("33.33%", secuencial.TextoPorcentajeEntregasSuperioresA45Minutos);

        ResultadoValidacion validacion = _validador.Comparar(secuencial, paralela);

        Assert.True(validacion.Coinciden);
        Assert.Equal(ValidadorResultados.CantidadDeIndicadores, validacion.CantidadIndicadoresComparados);
        Assert.Equal(9, validacion.CantidadIndicadoresComparados);
        Assert.Equal(0, validacion.CantidadDiferencias);
        Assert.Empty(validacion.Diferencias);
    }

    [Fact]
    public void ResultadosIguales_NoRegistranDiferencias()
    {
        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar(CrearSeisEscenarios());

        ResultadoValidacion validacion = _validador.Comparar(resultado, resultado);

        Assert.True(validacion.Coinciden);
        Assert.Equal(0, validacion.CantidadDiferencias);
        Assert.Equal(9, validacion.CantidadIndicadoresComparados);
    }

    [Fact]
    public void UnIndicadorBaseDistinto_RegistraSoloEseIndicador()
    {
        ResultadoSimulacion secuencial = Acumular((1000, 0, 0), (2000, 0, 0), (3500, 0, 0));
        ResultadoSimulacion paralela = Acumular((1100, 0, 0), (1900, 0, 0), (3500, 0, 0));

        ResultadoValidacion validacion = _validador.Comparar(secuencial, paralela);

        Assert.False(validacion.Coinciden);
        Assert.Equal(9, validacion.CantidadIndicadoresComparados);
        DiferenciaResultado diferencia = Assert.Single(validacion.Diferencias);
        Assert.Equal(nameof(ResultadoSimulacion.TiempoMinimoSegundos), diferencia.NombreIndicador);
        Assert.Equal(1000, diferencia.ValorSecuencial);
        Assert.Equal(1100, diferencia.ValorParalelo);
        Assert.Equal(secuencial.SumaTotalSegundos, paralela.SumaTotalSegundos);
        Assert.Equal(secuencial.PromedioSegundos, paralela.PromedioSegundos);
    }

    [Fact]
    public void VariosIndicadoresDistintos_RegistraTodasLasDiscrepancias()
    {
        ResultadoSimulacion secuencial = Acumular((480, 720, 300), (960, 1440, 600));
        ResultadoSimulacion paralela = Acumular((480, 720, 600), (960, 1440, 300));

        Assert.Equal(1500, secuencial.TiempoMinimoSegundos);
        Assert.Equal(3000, secuencial.TiempoMaximoSegundos);
        Assert.Equal(1, secuencial.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(1800, paralela.TiempoMinimoSegundos);
        Assert.Equal(2700, paralela.TiempoMaximoSegundos);
        Assert.Equal(0, paralela.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(secuencial.SumaTotalSegundos, paralela.SumaTotalSegundos);
        Assert.Equal(secuencial.PromedioSegundos, paralela.PromedioSegundos);

        ResultadoValidacion validacion = _validador.Comparar(secuencial, paralela);
        string[] nombres = Nombres(validacion);

        Assert.Equal(4, validacion.CantidadDiferencias);
        Assert.Contains(nameof(ResultadoSimulacion.TiempoMinimoSegundos), nombres);
        Assert.Contains(nameof(ResultadoSimulacion.TiempoMaximoSegundos), nombres);
        Assert.Contains(nameof(ResultadoSimulacion.CantidadEntregasSuperioresA45Minutos), nombres);
        Assert.Contains(nameof(ResultadoSimulacion.PorcentajeEntregasSuperioresA45Minutos), nombres);
        Assert.DoesNotContain(nameof(ResultadoSimulacion.PromedioSegundos), nombres);
    }

    [Fact]
    public void IndicadoresDerivadosDistintos_QuedanRegistrados()
    {
        ResultadoSimulacion secuencial = Acumular((480, 720, 300), (480, 720, 300));
        ResultadoSimulacion paralela = Acumular((480, 720, 300), (960, 1440, 600));

        ResultadoValidacion validacion = _validador.Comparar(secuencial, paralela);
        string[] nombres = Nombres(validacion);

        Assert.Contains(nameof(ResultadoSimulacion.PromedioSegundos), nombres);
        Assert.Contains(nameof(ResultadoSimulacion.PorcentajeEntregasHasta30Minutos), nombres);
        Assert.Contains(nameof(ResultadoSimulacion.PorcentajeEntregasSuperioresA45Minutos), nombres);
        Assert.Equal(1500d, ValorSecuencial<double>(validacion, nameof(ResultadoSimulacion.PromedioSegundos)));
        Assert.Equal(2250d, ValorParalelo<double>(validacion, nameof(ResultadoSimulacion.PromedioSegundos)));
        Assert.True(validacion.CantidadDiferencias > 1);
    }

    [Fact]
    public void DiferenciaDePromedio_SeDetectaAunqueElTextoDeDosDecimalesCoincida()
    {
        ResultadoSimulacion secuencial = CrearBloque(100_000, segundosDeLaEntregaDistinta: 2100);
        ResultadoSimulacion paralela = CrearBloque(100_000, segundosDeLaEntregaDistinta: 2250);

        Assert.Equal(secuencial.TextoPromedioSegundos, paralela.TextoPromedioSegundos);
        Assert.Equal("2100.00", secuencial.TextoPromedioSegundos);
        Assert.NotEqual(secuencial.PromedioSegundos, paralela.PromedioSegundos);

        ResultadoValidacion validacion = _validador.Comparar(secuencial, paralela);
        string[] nombres = Nombres(validacion);

        Assert.False(validacion.Coinciden);
        Assert.Equal(2, validacion.CantidadDiferencias);
        Assert.Contains(nameof(ResultadoSimulacion.SumaTotalSegundos), nombres);
        Assert.Contains(nameof(ResultadoSimulacion.PromedioSegundos), nombres);
        Assert.Equal(2100.003d, ValorSecuencial<double>(validacion, nameof(ResultadoSimulacion.PromedioSegundos)));
        Assert.Equal(2100.0045d, ValorParalelo<double>(validacion, nameof(ResultadoSimulacion.PromedioSegundos)));
    }

    [Fact]
    public void DosResultadosVacios_Coinciden()
    {
        ResultadoSimulacion secuencial = new SimulacionSecuencial().Ejecutar([]);
        ResultadoSimulacion paralela = new SimulacionParalela().Ejecutar([]);

        ResultadoValidacion validacion = _validador.Comparar(secuencial, paralela);

        Assert.True(validacion.Coinciden);
        Assert.Equal(9, validacion.CantidadIndicadoresComparados);
        Assert.Equal(0, validacion.CantidadDiferencias);
        Assert.Null(secuencial.TiempoMinimoSegundos);
        Assert.Equal(0L, secuencial.SumaTotalSegundos);
    }

    [Fact]
    public void ResultadoVacioYResultadoConEntregas_RegistraLosNulos()
    {
        ResultadoSimulacion vacio = new SimulacionSecuencial().Ejecutar([]);
        ResultadoSimulacion conCeroSegundos = Acumular((0, 0, 0));

        ResultadoValidacion validacion = _validador.Comparar(vacio, conCeroSegundos);

        Assert.False(validacion.Coinciden);
        Assert.DoesNotContain(validacion.Diferencias, diferencia => diferencia.NombreIndicador == nameof(ResultadoSimulacion.SumaTotalSegundos));
        Assert.Null(ValorSecuencial<object>(validacion, nameof(ResultadoSimulacion.TiempoMinimoSegundos)));
        Assert.Equal(0, ValorParalelo<int>(validacion, nameof(ResultadoSimulacion.TiempoMinimoSegundos)));
        Assert.Null(ValorSecuencial<object>(validacion, nameof(ResultadoSimulacion.PromedioSegundos)));
        Assert.Equal(0d, ValorParalelo<double>(validacion, nameof(ResultadoSimulacion.PromedioSegundos)));
    }

    [Fact]
    public void ArgumentosNulos_SeRechazan()
    {
        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar([]);

        Assert.Throws<ArgumentNullException>(() => _validador.Comparar(null!, resultado));
        Assert.Throws<ArgumentNullException>(() => _validador.Comparar(resultado, null!));
        Assert.Throws<ArgumentNullException>(() => _validador.Comparar(null!, null!));
    }

    [Fact]
    public void ColeccionDeDiferencias_NoPuedeModificarseDesdeFuera()
    {
        var origen = new List<DiferenciaResultado>
        {
            new(nameof(ResultadoSimulacion.CantidadEntregas), 1, 2)
        };
        var validacion = new ResultadoValidacion(9, origen);

        origen.Clear();
        origen.Add(new DiferenciaResultado(nameof(ResultadoSimulacion.SumaTotalSegundos), 3L, 4L));

        Assert.Equal(1, validacion.CantidadDiferencias);
        Assert.False(validacion.Coinciden);
        Assert.Equal(validacion.Diferencias.Count, validacion.CantidadDiferencias);

        var comoLista = Assert.IsAssignableFrom<IList<DiferenciaResultado>>(validacion.Diferencias);
        Assert.True(comoLista.IsReadOnly);
        Assert.Throws<NotSupportedException>(() => comoLista.Add(new DiferenciaResultado("Otro", 0, 1)));
        Assert.Equal(nameof(ResultadoSimulacion.CantidadEntregas), validacion.Diferencias[0].NombreIndicador);
        Assert.Equal(1, validacion.Diferencias[0].ValorSecuencial);
        Assert.Equal(2, validacion.Diferencias[0].ValorParalelo);
    }

    [Theory]
    [InlineData(10_000)]
    [InlineData(100_000)]
    [InlineData(1_000_000)]
    public void EscenariosGenerados_CoincidenEntreSecuencialYParalela(int cantidad)
    {
        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(SemillaDeReferencia).GenerarTodos(cantidad);
        ResultadoSimulacion secuencial = new SimulacionSecuencial().Ejecutar(escenarios);
        ResultadoSimulacion paralela = new SimulacionParalela().Ejecutar(escenarios);
        ResultadoValidacion validacion = _validador.Comparar(secuencial, paralela);

        Assert.Equal(cantidad, secuencial.CantidadEntregas);
        Assert.True(validacion.Coinciden);
        Assert.Equal(9, validacion.CantidadIndicadoresComparados);
        Assert.Equal(0, validacion.CantidadDiferencias);
    }

    [Fact]
    public void SemillasDistintas_CadaComparacionCoincideYLasSumasDifieren()
    {
        (ResultadoSimulacion sumaSemillaReferencia, ResultadoSimulacion paralelaReferencia) = EjecutarAmbas(SemillaDeReferencia, 2_000);
        (ResultadoSimulacion sumaOtraSemilla, ResultadoSimulacion paralelaOtra) = EjecutarAmbas(7, 2_000);

        Assert.True(_validador.Comparar(sumaSemillaReferencia, paralelaReferencia).Coinciden);
        Assert.True(_validador.Comparar(sumaOtraSemilla, paralelaOtra).Coinciden);
        Assert.NotEqual(sumaSemillaReferencia.SumaTotalSegundos, sumaOtraSemilla.SumaTotalSegundos);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    public void GradosDeParalelismo_CoincidenConLaSecuencial(int gradoMaximoParalelismo)
    {
        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(SemillaDeReferencia).GenerarTodos(10_000);
        ResultadoSimulacion secuencial = new SimulacionSecuencial().Ejecutar(escenarios);
        ResultadoSimulacion paralela = new SimulacionParalela().Ejecutar(escenarios, gradoMaximoParalelismo);
        ResultadoValidacion validacion = _validador.Comparar(secuencial, paralela);

        Assert.True(validacion.Coinciden);
        Assert.Equal(0, validacion.CantidadDiferencias);
        Assert.Equal(escenarios.Count, paralela.CantidadEntregas);
    }

    [Fact]
    public void RecorridoSecuencial_AccedeACadaPosicionUnaVez()
    {
        var lista = new ListaInstrumentadaDeEscenarios(new GeneradorEscenarios(SemillaDeReferencia).GenerarTodos(10_000));

        new SimulacionSecuencial().Ejecutar(lista);

        ComprobarAccesoUnico(lista);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    public void RecorridoParalelo_AccedeACadaPosicionUnaVez(int gradoMaximoParalelismo)
    {
        var lista = new ListaInstrumentadaDeEscenarios(new GeneradorEscenarios(SemillaDeReferencia).GenerarTodos(10_000));

        new SimulacionParalela().Ejecutar(lista, gradoMaximoParalelismo);

        ComprobarAccesoUnico(lista);
    }

    private static void ComprobarAccesoUnico(ListaInstrumentadaDeEscenarios lista)
    {
        int total = 0;
        for (int indice = 0; indice < lista.Count; indice++)
        {
            int accesos = lista.ObtenerAccesos(indice);
            Assert.Equal(1, accesos);
            total += accesos;
        }

        Assert.Equal(lista.Count, total);
    }

    private static (ResultadoSimulacion Secuencial, ResultadoSimulacion Paralela) EjecutarAmbas(int semilla, int cantidad)
    {
        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(semilla).GenerarTodos(cantidad);
        return (new SimulacionSecuencial().Ejecutar(escenarios), new SimulacionParalela().Ejecutar(escenarios));
    }

    private static ResultadoSimulacion Acumular(params (int primero, int segundo, int tercero)[] tramos)
    {
        var acumulador = new AcumuladorResultados();
        for (int indice = 0; indice < tramos.Length; indice++)
        {
            (int primero, int segundo, int tercero) = tramos[indice];
            acumulador.Agregar(new ResultadoEntrega(indice + 1, primero, segundo, tercero));
        }

        return acumulador.CrearResultado();
    }

    private static ResultadoSimulacion CrearBloque(int cantidad, int segundosDeLaEntregaDistinta)
    {
        var acumulador = new AcumuladorResultados();
        acumulador.Agregar(new ResultadoEntrega(1, 480, 720, 300));
        acumulador.Agregar(new ResultadoEntrega(2, 960, 1440, 600));

        for (int identificador = 3; identificador < cantidad; identificador++)
        {
            acumulador.Agregar(new ResultadoEntrega(identificador, 720, 1080, 300));
        }

        if (segundosDeLaEntregaDistinta == 2250)
        {
            acumulador.Agregar(new ResultadoEntrega(cantidad, 720, 1080, 450));
        }
        else
        {
            acumulador.Agregar(new ResultadoEntrega(cantidad, 720, 1080, 300));
        }

        return acumulador.CrearResultado();
    }

    private static string[] Nombres(ResultadoValidacion validacion)
    {
        return validacion.Diferencias.Select(diferencia => diferencia.NombreIndicador).ToArray();
    }

    private static T ValorSecuencial<T>(ResultadoValidacion validacion, string nombreIndicador)
    {
        return (T)validacion.Diferencias.Single(diferencia => diferencia.NombreIndicador == nombreIndicador).ValorSecuencial!;
    }

    private static T ValorParalelo<T>(ResultadoValidacion validacion, string nombreIndicador)
    {
        return (T)validacion.Diferencias.Single(diferencia => diferencia.NombreIndicador == nombreIndicador).ValorParalelo!;
    }

    private static IReadOnlyList<Escenario> CrearSeisEscenarios()
    {
        return
        [
            Escenario.Crear(1, 59, 0, 59),
            Escenario.Crear(2, 0, 59, 99),
            Escenario.Crear(3, 0, 60, 90),
            Escenario.Crear(4, 90, 99, 59),
            Escenario.Crear(5, 89, 90, 99),
            Escenario.Crear(6, 90, 99, 90)
        ];
    }
}
