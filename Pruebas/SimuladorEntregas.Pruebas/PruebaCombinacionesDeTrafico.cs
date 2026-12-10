using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Recorre las 27 combinaciones de tráfico con una referencia propia.
/// Esa referencia no llama a CalcularResultado ni a Tramo.CalcularTiempoSegundos.
/// </summary>
public class PruebaCombinacionesDeTrafico
{
    private const int BasePrimerTramo = 480;
    private const int BaseSegundoTramo = 720;
    private const int BaseTercerTramo = 300;
    private const int TiempoMinimoSegundos = 1500;
    private const int TiempoMaximoSegundos = 3000;

    public static IEnumerable<object[]> Las27Combinaciones()
    {
        for (int primerNivel = 0; primerNivel < 3; primerNivel++)
        {
            for (int segundoNivel = 0; segundoNivel < 3; segundoNivel++)
            {
                for (int tercerNivel = 0; tercerNivel < 3; tercerNivel++)
                {
                    yield return [primerNivel, segundoNivel, tercerNivel];
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(Las27Combinaciones))]
    public void CadaCombinacion_AjustaLosTramosYClasificaConLaReferencia(int primerNivel, int segundoNivel, int tercerNivel)
    {
        int esperadoPrimerTramo = TiempoAjustado(BasePrimerTramo, primerNivel);
        int esperadoSegundoTramo = TiempoAjustado(BaseSegundoTramo, segundoNivel);
        int esperadoTercerTramo = TiempoAjustado(BaseTercerTramo, tercerNivel);
        int esperadoTotal = esperadoPrimerTramo + esperadoSegundoTramo + esperadoTercerTramo;
        bool esperadaRapida = esperadoTotal <= 1800;
        bool esperadaDemorada = esperadoTotal > 2700;

        Escenario escenario = Escenario.Crear(1, TraficoDe(primerNivel), TraficoDe(segundoNivel), TraficoDe(tercerNivel));
        ResultadoEntrega observado = escenario.CalcularResultado();
        ResultadoSimulacion acumulado = new SimulacionSecuencial().Ejecutar([escenario]);

        Assert.Equal(esperadoPrimerTramo, observado.TiempoPrimerTramoSegundos);
        Assert.Equal(esperadoSegundoTramo, observado.TiempoSegundoTramoSegundos);
        Assert.Equal(esperadoTercerTramo, observado.TiempoTercerTramoSegundos);
        Assert.Equal(esperadoTotal, observado.TiempoTotalSegundos);
        Assert.InRange(esperadoTotal, TiempoMinimoSegundos, TiempoMaximoSegundos);
        Assert.Equal(esperadaRapida ? 1 : 0, acumulado.CantidadEntregasHasta30Minutos);
        Assert.Equal(esperadaDemorada ? 1 : 0, acumulado.CantidadEntregasSuperioresA45Minutos);
        Assert.Equal(esperadoTotal, acumulado.TiempoMinimoSegundos);
        Assert.Equal(esperadoTotal, acumulado.TiempoMaximoSegundos);

        if (esperadoTotal == 1800)
        {
            Assert.True(esperadaRapida);
            Assert.False(esperadaDemorada);
            Assert.Equal(1, acumulado.CantidadEntregasHasta30Minutos);
            Assert.Equal(0, acumulado.CantidadEntregasSuperioresA45Minutos);
        }

        if (esperadoTotal == 2700)
        {
            Assert.False(esperadaRapida);
            Assert.False(esperadaDemorada);
            Assert.Equal(0, acumulado.CantidadEntregasHasta30Minutos);
            Assert.Equal(0, acumulado.CantidadEntregasSuperioresA45Minutos);
        }
    }

    [Fact]
    public void ExtremosDeLas27_Son1500Y3000YLosLimitesQuedanCubiertos()
    {
        var totales = new List<int>();
        bool huboTreinta = false;
        bool huboCuarentaYCinco = false;

        foreach (object[] combinacion in Las27Combinaciones())
        {
            int total = TiempoAjustado(BasePrimerTramo, (int)combinacion[0])
                + TiempoAjustado(BaseSegundoTramo, (int)combinacion[1])
                + TiempoAjustado(BaseTercerTramo, (int)combinacion[2]);
            totales.Add(total);
            huboTreinta |= total == 1800;
            huboCuarentaYCinco |= total == 2700;
        }

        Assert.Equal(27, totales.Count);
        Assert.Equal(TiempoMinimoSegundos, totales.Min());
        Assert.Equal(TiempoMaximoSegundos, totales.Max());
        Assert.True(huboTreinta);
        Assert.True(huboCuarentaYCinco);
        Assert.Equal(1500, TiempoAjustado(BasePrimerTramo, 0) + TiempoAjustado(BaseSegundoTramo, 0) + TiempoAjustado(BaseTercerTramo, 0));
        Assert.Equal(3000, TiempoAjustado(BasePrimerTramo, 2) + TiempoAjustado(BaseSegundoTramo, 2) + TiempoAjustado(BaseTercerTramo, 2));
    }

    [Fact]
    public void DistribucionTeorica_SumaUnoYElTiempoEsperadoEs1875Segundos()
    {
        List<CombinacionTeorica> combinaciones = EnumerarTeoria();

        Assert.Equal(27, combinaciones.Count);
        Assert.Equal(1m, combinaciones.Sum(combinacion => combinacion.Probabilidad));
        Assert.Equal(1875m, TiempoEsperado(combinaciones));
        Assert.Equal(31.25m, TiempoEsperado(combinaciones) / 60m);
        Assert.Equal(0.468m, Probabilidad(combinaciones, clase => clase == ClaseTeorica.Rapida));
        Assert.Equal(0.525m, Probabilidad(combinaciones, clase => clase == ClaseTeorica.Intermedia));
        Assert.Equal(0.007m, Probabilidad(combinaciones, clase => clase == ClaseTeorica.Demorada));
    }

    [Fact]
    public void HistoricosDeLaSemilla2026_SeComparanConLaTeoriaSinNuevaSimulacion()
    {
        List<CombinacionTeorica> combinaciones = EnumerarTeoria();
        decimal probabilidadRapida = Probabilidad(combinaciones, clase => clase == ClaseTeorica.Rapida);
        decimal probabilidadIntermedia = Probabilidad(combinaciones, clase => clase == ClaseTeorica.Intermedia);
        decimal probabilidadDemorada = Probabilidad(combinaciones, clase => clase == ClaseTeorica.Demorada);
        const decimal tiempoEsperado = 1875m;

        ComparacionHistorica diezMil = Comparar(10_000, 18_799_560, 4642, 68, tiempoEsperado, probabilidadRapida, probabilidadIntermedia, probabilidadDemorada);
        ComparacionHistorica cienMil = Comparar(100_000, 187_614_300, 46_707, 678, tiempoEsperado, probabilidadRapida, probabilidadIntermedia, probabilidadDemorada);
        ComparacionHistorica unMillon = Comparar(1_000_000, 1_875_230_250, 467_937, 7_027, tiempoEsperado, probabilidadRapida, probabilidadIntermedia, probabilidadDemorada);

        Assert.Equal(4.956m, diezMil.DiferenciaAbsolutaDelPromedio);
        Assert.Equal(-0.38m, diezMil.PuntosDeRapidas);
        Assert.Equal(0.40m, diezMil.PuntosDeIntermedias);
        Assert.Equal(-0.02m, diezMil.PuntosDeDemoradas);

        Assert.Equal(1.143m, cienMil.DiferenciaAbsolutaDelPromedio);
        Assert.Equal(-0.093m, cienMil.PuntosDeRapidas);
        Assert.Equal(0.115m, cienMil.PuntosDeIntermedias);
        Assert.Equal(-0.022m, cienMil.PuntosDeDemoradas);

        Assert.Equal(0.23025m, unMillon.DiferenciaAbsolutaDelPromedio);
        Assert.Equal(-0.0063m, unMillon.PuntosDeRapidas);
        Assert.Equal(0.0036m, unMillon.PuntosDeIntermedias);
        Assert.Equal(0.0027m, unMillon.PuntosDeDemoradas);
    }

    private static ComparacionHistorica Comparar(
        int cantidad,
        long sumaPublicada,
        int rapidasPublicadas,
        int demoradasPublicadas,
        decimal tiempoEsperado,
        decimal probabilidadRapida,
        decimal probabilidadIntermedia,
        decimal probabilidadDemorada)
    {
        int intermedias = cantidad - rapidasPublicadas - demoradasPublicadas;
        decimal promedio = (decimal)sumaPublicada / cantidad;
        return new ComparacionHistorica(
            Math.Abs(promedio - tiempoEsperado),
            Puntos(rapidasPublicadas, cantidad, probabilidadRapida),
            Puntos(intermedias, cantidad, probabilidadIntermedia),
            Puntos(demoradasPublicadas, cantidad, probabilidadDemorada));
    }

    private static decimal Puntos(int conteo, int cantidad, decimal probabilidad)
    {
        return ((decimal)conteo / cantidad - probabilidad) * 100m;
    }

    private static List<CombinacionTeorica> EnumerarTeoria()
    {
        decimal[] probabilidad = [0.60m, 0.30m, 0.10m];
        var combinaciones = new List<CombinacionTeorica>(27);
        for (int primerNivel = 0; primerNivel < 3; primerNivel++)
        {
            for (int segundoNivel = 0; segundoNivel < 3; segundoNivel++)
            {
                for (int tercerNivel = 0; tercerNivel < 3; tercerNivel++)
                {
                    int total = TiempoAjustado(BasePrimerTramo, primerNivel)
                        + TiempoAjustado(BaseSegundoTramo, segundoNivel)
                        + TiempoAjustado(BaseTercerTramo, tercerNivel);
                    ClaseTeorica clase = total <= 1800
                        ? ClaseTeorica.Rapida
                        : total > 2700 ? ClaseTeorica.Demorada : ClaseTeorica.Intermedia;
                    combinaciones.Add(new CombinacionTeorica(
                        total,
                        probabilidad[primerNivel] * probabilidad[segundoNivel] * probabilidad[tercerNivel],
                        clase));
                }
            }
        }

        return combinaciones;
    }

    private static decimal TiempoEsperado(IEnumerable<CombinacionTeorica> combinaciones)
    {
        return combinaciones.Sum(combinacion => combinacion.TiempoTotalSegundos * combinacion.Probabilidad);
    }

    private static decimal Probabilidad(IEnumerable<CombinacionTeorica> combinaciones, Func<ClaseTeorica, bool> seleccionar)
    {
        return combinaciones.Where(combinacion => seleccionar(combinacion.Clase)).Sum(combinacion => combinacion.Probabilidad);
    }

    private static int TiempoAjustado(int tiempoBase, int nivel)
    {
        return nivel switch
        {
            0 => tiempoBase,
            1 => tiempoBase * 3 / 2,
            2 => tiempoBase * 2,
            _ => throw new ArgumentOutOfRangeException(nameof(nivel), nivel, "Nivel de la referencia no reconocido.")
        };
    }

    private static int TraficoDe(int nivel)
    {
        return nivel switch
        {
            0 => 0,
            1 => 60,
            2 => 90,
            _ => throw new ArgumentOutOfRangeException(nameof(nivel), nivel, "Nivel de la referencia no reconocido.")
        };
    }

    private enum ClaseTeorica
    {
        Rapida,
        Intermedia,
        Demorada
    }

    private sealed record CombinacionTeorica(int TiempoTotalSegundos, decimal Probabilidad, ClaseTeorica Clase);

    private sealed record ComparacionHistorica(
        decimal DiferenciaAbsolutaDelPromedio,
        decimal PuntosDeRapidas,
        decimal PuntosDeIntermedias,
        decimal PuntosDeDemoradas);
}
