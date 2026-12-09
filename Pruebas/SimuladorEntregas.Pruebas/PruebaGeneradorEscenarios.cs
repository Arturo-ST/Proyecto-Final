using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba que cada simulación obtiene su propio escenario, siempre el mismo para una semilla y un identificador.
/// </summary>
public class PruebaGeneradorEscenarios
{
    [Fact]
    public void MismaSemillaEIdentificador_ProducenElMismoEscenario()
    {
        var primero = new GeneradorEscenarios(2026).Generar(8);
        var repetido = new GeneradorEscenarios(2026).Generar(8);

        SonElMismoEscenario(primero, repetido);
    }

    [Fact]
    public void Identificador_NoDependeDelOrdenDeGeneracion()
    {
        var aislado = new GeneradorEscenarios(42).Generar(7);

        var generador = new GeneradorEscenarios(42);
        generador.Generar(1);
        generador.Generar(2);
        generador.Generar(3);
        Escenario despuesDeOtras = generador.Generar(7);

        SonElMismoEscenario(aislado, despuesDeOtras);
    }

    [Fact]
    public void LotePrevio_CoincideConCadaSimulacionAislada()
    {
        const int semilla = 15;
        const int cantidad = 12;
        IReadOnlyList<Escenario> lote = new GeneradorEscenarios(semilla).GenerarTodos(cantidad);

        Assert.Equal(cantidad, lote.Count);

        for (int identificador = cantidad; identificador >= 1; identificador--)
        {
            Escenario aislado = new GeneradorEscenarios(semilla).Generar(identificador);
            SonElMismoEscenario(aislado, lote[identificador - 1]);
        }
    }

    [Fact]
    public void EscenarioGenerado_SePuedeCalcularMasDeUnaVez()
    {
        Escenario escenario = new GeneradorEscenarios(3).Generar(4);
        ResultadoEntrega primera = escenario.CalcularResultado();
        ResultadoEntrega segunda = escenario.CalcularResultado();

        Assert.Equal(escenario.Identificador, primera.IdentificadorSimulacion);
        Assert.Equal(primera.TiempoPrimerTramoSegundos, segunda.TiempoPrimerTramoSegundos);
        Assert.Equal(primera.TiempoSegundoTramoSegundos, segunda.TiempoSegundoTramoSegundos);
        Assert.Equal(primera.TiempoTercerTramoSegundos, segunda.TiempoTercerTramoSegundos);
        Assert.Equal(primera.TiempoTotalSegundos, segunda.TiempoTotalSegundos);
        Assert.Equal(
            primera.TiempoPrimerTramoSegundos + primera.TiempoSegundoTramoSegundos + primera.TiempoTercerTramoSegundos,
            primera.TiempoTotalSegundos);
    }

    [Fact]
    public void ValoresDeTrafico_EstanEntre0Y99()
    {
        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(99).GenerarTodos(40);

        foreach (Escenario escenario in escenarios)
        {
            Assert.InRange(escenario.PrimerTramo.ValorTrafico, 0, 99);
            Assert.InRange(escenario.SegundoTramo.ValorTrafico, 0, 99);
            Assert.InRange(escenario.TercerTramo.ValorTrafico, 0, 99);
        }
    }

    [Fact]
    public void OtraSemilla_CambiaAlMenosUnEscenario()
    {
        IReadOnlyList<Escenario> semillaUno = new GeneradorEscenarios(1).GenerarTodos(20);
        IReadOnlyList<Escenario> semillaDos = new GeneradorEscenarios(2).GenerarTodos(20);
        bool algunoDifiere = false;

        for (int indice = 0; indice < semillaUno.Count; indice++)
        {
            if (semillaUno[indice].PrimerTramo.ValorTrafico != semillaDos[indice].PrimerTramo.ValorTrafico
                || semillaUno[indice].SegundoTramo.ValorTrafico != semillaDos[indice].SegundoTramo.ValorTrafico
                || semillaUno[indice].TercerTramo.ValorTrafico != semillaDos[indice].TercerTramo.ValorTrafico)
            {
                algunoDifiere = true;
                break;
            }
        }

        Assert.True(algunoDifiere);
    }

    private static void SonElMismoEscenario(Escenario esperado, Escenario obtenido)
    {
        Assert.Equal(esperado.Identificador, obtenido.Identificador);
        Assert.Equal(esperado.PrimerTramo.ValorTrafico, obtenido.PrimerTramo.ValorTrafico);
        Assert.Equal(esperado.SegundoTramo.ValorTrafico, obtenido.SegundoTramo.ValorTrafico);
        Assert.Equal(esperado.TercerTramo.ValorTrafico, obtenido.TercerTramo.ValorTrafico);
        Assert.Equal(esperado.PrimerTramo.TiempoSegundos, obtenido.PrimerTramo.TiempoSegundos);
        Assert.Equal(esperado.SegundoTramo.TiempoSegundos, obtenido.SegundoTramo.TiempoSegundos);
        Assert.Equal(esperado.TercerTramo.TiempoSegundos, obtenido.TercerTramo.TiempoSegundos);
        Assert.Equal(esperado.CalcularResultado().TiempoTotalSegundos, obtenido.CalcularResultado().TiempoTotalSegundos);
    }
}
