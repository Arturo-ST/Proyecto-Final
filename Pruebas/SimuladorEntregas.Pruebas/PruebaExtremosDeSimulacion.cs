using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Cubre nulos, clasificaciones uniformes, el orden de la combinación y grados que no reparten la lista en partes iguales.
/// Contar accesos no demuestra, por sí solo, que no haya condiciones de carrera.
/// </summary>
public class PruebaExtremosDeSimulacion
{
    [Fact]
    public void ColeccionNula_SeRechazaEnAmbasSimulaciones()
    {
        Assert.Throws<ArgumentNullException>(() => new SimulacionSecuencial().Ejecutar(null!));
        Assert.Throws<ArgumentNullException>(() => new SimulacionParalela().Ejecutar(null!));
        Assert.Throws<ArgumentNullException>(() => new SimulacionParalela().Ejecutar(null!, 2));
    }

    [Fact]
    public void ElementoNulo_SeRechazaEnAmbasSimulaciones()
    {
        Escenario[] escenarios = [Escenario.Crear(1, 0, 0, 0), null!];

        ArgumentException secuencial = Assert.Throws<ArgumentException>(() => new SimulacionSecuencial().Ejecutar(escenarios));
        Exception paralela = Assert.ThrowsAny<Exception>(() => new SimulacionParalela().Ejecutar(escenarios, 2));
        ArgumentException argumentoParalelo = paralela as ArgumentException
            ?? Assert.IsAssignableFrom<AggregateException>(paralela).InnerExceptions.OfType<ArgumentException>().Single();

        Assert.Contains("nulos", secuencial.Message, StringComparison.Ordinal);
        Assert.Contains("nulos", argumentoParalelo.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TodasRapidasYTodasDemoradas_RespetanLosConteos()
    {
        ResultadoSimulacion rapidas = new SimulacionSecuencial().Ejecutar(
        [
            Escenario.Crear(1, 0, 0, 0),
            Escenario.Crear(2, 59, 59, 59)
        ]);
        ResultadoSimulacion demoradas = new SimulacionParalela().Ejecutar(
        [
            Escenario.Crear(1, 90, 90, 90),
            Escenario.Crear(2, 99, 99, 99)
        ], 4);

        Assert.Equal(2, rapidas.CantidadEntregasHasta30Minutos);
        Assert.Equal(0, rapidas.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(100d, rapidas.PorcentajeEntregasHasta30Minutos);
        Assert.Equal(0d, rapidas.PorcentajeEntregasSuperioresA45Minutos);
        Assert.Equal(2, demoradas.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(0, demoradas.CantidadEntregasHasta30Minutos);
        ComprobarInvariantes(rapidas, 2);
        ComprobarInvariantes(demoradas, 2);
    }

    [Fact]
    public void LimitesExactos_QuedanRapidoYNoDemorado()
    {
        ResultadoSimulacion resultado = new SimulacionSecuencial().Ejecutar(
        [
            Escenario.Crear(1, 0, 59, 99),
            Escenario.Crear(2, 90, 99, 59)
        ]);

        Assert.Equal(1800, resultado.TiempoMinimoSegundos);
        Assert.Equal(2700, resultado.TiempoMaximoSegundos);
        Assert.Equal(1, resultado.CantidadEntregasHasta30Minutos);
        Assert.Equal(0, resultado.CantidadEntregasSuperioresA45Minutos);
        ComprobarInvariantes(resultado, 2);
    }

    [Fact]
    public void AcumuladoresEnDistintoOrden_ConservanMinimoYMaximo()
    {
        AcumuladorResultados rapido = Acumular(1500);
        AcumuladorResultados intermedio = Acumular(2100);
        AcumuladorResultados demorado = Acumular(3000);

        var primero = new AcumuladorResultados();
        primero.Combinar(rapido);
        primero.Combinar(intermedio);
        primero.Combinar(demorado);
        primero.Combinar(new AcumuladorResultados());

        var segundo = new AcumuladorResultados();
        segundo.Combinar(new AcumuladorResultados());
        segundo.Combinar(demorado);
        segundo.Combinar(rapido);
        segundo.Combinar(intermedio);

        ResultadoSimulacion unOrden = primero.CrearResultado();
        ResultadoSimulacion otroOrden = segundo.CrearResultado();

        Assert.Equal(1500, unOrden.TiempoMinimoSegundos);
        Assert.Equal(3000, unOrden.TiempoMaximoSegundos);
        Assert.Equal(unOrden.SumaTotalSegundos, otroOrden.SumaTotalSegundos);
        Assert.Equal(unOrden.TiempoMinimoSegundos, otroOrden.TiempoMinimoSegundos);
        Assert.Equal(unOrden.TiempoMaximoSegundos, otroOrden.TiempoMaximoSegundos);
        Assert.Equal(unOrden.CantidadEntregasHasta30Minutos, otroOrden.CantidadEntregasHasta30Minutos);
        Assert.Equal(unOrden.CantidadEntregasSuperioresA45Minutos, otroOrden.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(6600L, unOrden.SumaTotalSegundos);
        ComprobarInvariantes(unOrden, 3);
        Assert.Throws<ArgumentNullException>(() => rapido.Combinar(null!));
        Assert.Throws<ArgumentNullException>(() => rapido.Agregar(null!));
    }

    [Theory]
    [InlineData(7, 3)]
    [InlineData(7, 16)]
    [InlineData(2, int.MaxValue)]
    public void GradoMayorONoUniforme_CoincideConLaSecuencialYVisitaCadaIndiceUnaVez(int cantidad, int grado)
    {
        IReadOnlyList<Escenario> origen = new GeneradorEscenarios(2026).GenerarTodos(cantidad);
        var lista = new ListaInstrumentadaDeEscenarios(origen);
        ResultadoSimulacion secuencial = new SimulacionSecuencial().Ejecutar(origen);
        ResultadoSimulacion paralela = new SimulacionParalela().Ejecutar(lista, grado);

        Assert.Equal(secuencial.CantidadEntregas, paralela.CantidadEntregas);
        Assert.Equal(secuencial.SumaTotalSegundos, paralela.SumaTotalSegundos);
        Assert.Equal(secuencial.TiempoMinimoSegundos, paralela.TiempoMinimoSegundos);
        Assert.Equal(secuencial.TiempoMaximoSegundos, paralela.TiempoMaximoSegundos);
        Assert.Equal(secuencial.PromedioSegundos, paralela.PromedioSegundos);
        Assert.Equal(secuencial.CantidadEntregasHasta30Minutos, paralela.CantidadEntregasHasta30Minutos);
        Assert.Equal(secuencial.CantidadEntregasSuperioresA45Minutos, paralela.CantidadEntregasSuperioresA45Minutos);
        ComprobarInvariantes(paralela, cantidad);

        for (int indice = 0; indice < lista.Count; indice++)
        {
            Assert.Equal(1, lista.ObtenerAccesos(indice));
        }
    }

    [Fact]
    public void GradoMinimoEntero_SeRechaza()
    {
        IReadOnlyList<Escenario> escenarios = [Escenario.Crear(1, 0, 0, 0)];

        Assert.Throws<ArgumentOutOfRangeException>(() => new SimulacionParalela().Ejecutar(escenarios, int.MinValue));
    }

    private static AcumuladorResultados Acumular(int tiempoTotalSegundos)
    {
        var acumulador = new AcumuladorResultados();
        acumulador.Agregar(new ResultadoEntrega(tiempoTotalSegundos, tiempoTotalSegundos, 0, 0));
        return acumulador;
    }

    private static void ComprobarInvariantes(ResultadoSimulacion resultado, int cantidadEsperada)
    {
        Assert.Equal(cantidadEsperada, resultado.CantidadEntregas);
        Assert.True(resultado.CantidadEntregasHasta30Minutos <= resultado.CantidadEntregas);
        Assert.True(resultado.CantidadEntregasSuperioresA45Minutos <= resultado.CantidadEntregas);
        Assert.True(resultado.CantidadEntregasHasta30Minutos + resultado.CantidadEntregasSuperioresA45Minutos <= resultado.CantidadEntregas);

        if (cantidadEsperada == 0)
        {
            Assert.Null(resultado.TiempoMinimoSegundos);
            Assert.Null(resultado.TiempoMaximoSegundos);
            Assert.Null(resultado.PromedioSegundos);
            Assert.Null(resultado.PorcentajeEntregasHasta30Minutos);
            Assert.Null(resultado.PorcentajeEntregasSuperioresA45Minutos);
            return;
        }

        Assert.NotNull(resultado.TiempoMinimoSegundos);
        Assert.NotNull(resultado.TiempoMaximoSegundos);
        Assert.True(resultado.TiempoMinimoSegundos <= resultado.TiempoMaximoSegundos);
        Assert.InRange(resultado.PromedioSegundos!.Value, resultado.TiempoMinimoSegundos!.Value, resultado.TiempoMaximoSegundos!.Value);
        Assert.InRange(resultado.PorcentajeEntregasHasta30Minutos!.Value, 0d, 100d);
        Assert.InRange(resultado.PorcentajeEntregasSuperioresA45Minutos!.Value, 0d, 100d);
    }
}
