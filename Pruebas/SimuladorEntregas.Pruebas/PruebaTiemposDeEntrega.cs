using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba los tiempos de los tres tramos y los límites de 30 y 45 minutos.
/// </summary>
public class PruebaTiemposDeEntrega
{
    [Fact]
    public void NormalModeradoYCongestionado_Suman36Minutos()
    {
        ResultadoEntrega resultado = Calcular(0, 60, 90);

        Assert.Equal(NivelTrafico.Normal, NivelDe(0));
        Assert.Equal(NivelTrafico.Moderado, NivelDe(60));
        Assert.Equal(NivelTrafico.Congestionado, NivelDe(90));
        Assert.Equal(8 * Tramo.SegundosPorMinuto, resultado.TiempoPrimerTramoSegundos);
        Assert.Equal(18 * Tramo.SegundosPorMinuto, resultado.TiempoSegundoTramoSegundos);
        Assert.Equal(10 * Tramo.SegundosPorMinuto, resultado.TiempoTercerTramoSegundos);
        Assert.Equal(36 * Tramo.SegundosPorMinuto, resultado.TiempoTotalSegundos);
    }

    [Fact]
    public void NormalNormalYNormal_Suman25Minutos()
    {
        ResultadoEntrega resultado = Calcular(59, 0, 59);

        Assert.Equal(8 * Tramo.SegundosPorMinuto, resultado.TiempoPrimerTramoSegundos);
        Assert.Equal(12 * Tramo.SegundosPorMinuto, resultado.TiempoSegundoTramoSegundos);
        Assert.Equal(5 * Tramo.SegundosPorMinuto, resultado.TiempoTercerTramoSegundos);
        Assert.Equal(25 * Tramo.SegundosPorMinuto, resultado.TiempoTotalSegundos);
    }

    [Fact]
    public void CongestionadoCongestionadoYCongestionado_Suman50Minutos()
    {
        ResultadoEntrega resultado = Calcular(90, 99, 90);

        Assert.Equal(16 * Tramo.SegundosPorMinuto, resultado.TiempoPrimerTramoSegundos);
        Assert.Equal(24 * Tramo.SegundosPorMinuto, resultado.TiempoSegundoTramoSegundos);
        Assert.Equal(10 * Tramo.SegundosPorMinuto, resultado.TiempoTercerTramoSegundos);
        Assert.Equal(50 * Tramo.SegundosPorMinuto, resultado.TiempoTotalSegundos);
        Assert.True(resultado.TiempoTotalSegundos > 45 * Tramo.SegundosPorMinuto);
    }

    [Fact]
    public void NormalNormalYCongestionado_Suman30Minutos()
    {
        ResultadoEntrega resultado = Calcular(0, 59, 99);

        Assert.Equal(30 * Tramo.SegundosPorMinuto, resultado.TiempoTotalSegundos);
        Assert.True(resultado.TiempoTotalSegundos <= 30 * Tramo.SegundosPorMinuto);
    }

    [Fact]
    public void CongestionadoCongestionadoYNormal_Suman45Minutos()
    {
        ResultadoEntrega resultado = Calcular(90, 99, 59);

        Assert.Equal(16 * Tramo.SegundosPorMinuto, resultado.TiempoPrimerTramoSegundos);
        Assert.Equal(24 * Tramo.SegundosPorMinuto, resultado.TiempoSegundoTramoSegundos);
        Assert.Equal(5 * Tramo.SegundosPorMinuto, resultado.TiempoTercerTramoSegundos);
        Assert.Equal(45 * Tramo.SegundosPorMinuto, resultado.TiempoTotalSegundos);
        Assert.False(resultado.TiempoTotalSegundos > 45 * Tramo.SegundosPorMinuto);
    }

    [Fact]
    public void ModeradoCongestionadoYCongestionado_Superan45Minutos()
    {
        ResultadoEntrega resultado = Calcular(89, 90, 99);

        Assert.Equal(12 * Tramo.SegundosPorMinuto, resultado.TiempoPrimerTramoSegundos);
        Assert.Equal(24 * Tramo.SegundosPorMinuto, resultado.TiempoSegundoTramoSegundos);
        Assert.Equal(10 * Tramo.SegundosPorMinuto, resultado.TiempoTercerTramoSegundos);
        Assert.Equal(46 * Tramo.SegundosPorMinuto, resultado.TiempoTotalSegundos);
        Assert.True(resultado.TiempoTotalSegundos > 45 * Tramo.SegundosPorMinuto);
    }

    [Fact]
    public void ExtremosDeCadaNivel_CompartenElMismoTiempo()
    {
        int tiempoBase = Tramo.TiempoBaseAvenidaAZonaSegundos;

        Assert.Equal(Tiempo(tiempoBase, 0), Tiempo(tiempoBase, 59));
        Assert.Equal(Tiempo(tiempoBase, 60), Tiempo(tiempoBase, 89));
        Assert.Equal(Tiempo(tiempoBase, 90), Tiempo(tiempoBase, 99));
        Assert.NotEqual(Tiempo(tiempoBase, 59), Tiempo(tiempoBase, 60));
        Assert.NotEqual(Tiempo(tiempoBase, 89), Tiempo(tiempoBase, 90));
    }

    [Fact]
    public void ValorDeTraficoFueraDeRango_SeRechaza()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Tramo.ClasificarTrafico(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Tramo.ClasificarTrafico(100));
    }

    private static ResultadoEntrega Calcular(int traficoPrimerTramo, int traficoSegundoTramo, int traficoTercerTramo)
    {
        return Escenario.Crear(1, traficoPrimerTramo, traficoSegundoTramo, traficoTercerTramo).CalcularResultado();
    }

    private static NivelTrafico NivelDe(int valorTrafico)
    {
        return Tramo.ClasificarTrafico(valorTrafico);
    }

    private static int Tiempo(int tiempoBaseSegundos, int valorTrafico)
    {
        return new Tramo("Tramo de prueba", tiempoBaseSegundos, valorTrafico).TiempoSegundos;
    }
}
