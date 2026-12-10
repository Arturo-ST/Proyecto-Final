using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Cubre semillas y cantidades que las pruebas anteriores no recorrían.
/// No exige que dos semillas distintas produzcan escenarios distintos en cada identificador.
/// </summary>
public class PruebaExtremosDeGeneracion
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void SemillasExtremas_SonReproduciblesYElTraficoCabeEn0A99(int semilla)
    {
        var generador = new GeneradorEscenarios(semilla);
        Escenario primero = generador.Generar(1);
        Escenario repetido = new GeneradorEscenarios(semilla).Generar(1);
        IReadOnlyList<Escenario> lote = generador.GenerarTodos(3);

        Assert.Equal(primero.PrimerTramo.ValorTrafico, repetido.PrimerTramo.ValorTrafico);
        Assert.Equal(primero.SegundoTramo.ValorTrafico, repetido.SegundoTramo.ValorTrafico);
        Assert.Equal(primero.TercerTramo.ValorTrafico, repetido.TercerTramo.ValorTrafico);
        Assert.Equal([1, 2, 3], lote.Select(escenario => escenario.Identificador).ToArray());
        Assert.Equal(primero.PrimerTramo.ValorTrafico, lote[0].PrimerTramo.ValorTrafico);

        foreach (Escenario escenario in lote)
        {
            Assert.InRange(escenario.PrimerTramo.ValorTrafico, 0, 99);
            Assert.InRange(escenario.SegundoTramo.ValorTrafico, 0, 99);
            Assert.InRange(escenario.TercerTramo.ValorTrafico, 0, 99);
        }
    }

    [Fact]
    public void CantidadCero_DevuelveUnaListaVacia()
    {
        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(2026).GenerarTodos(0);

        Assert.Empty(escenarios);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void CantidadNegativa_SeRechaza(int cantidad)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GeneradorEscenarios(2026).GenerarTodos(cantidad));
    }

    [Fact]
    public void IdentificadoresExtremos_SePuedenPedirSolosYRepetir()
    {
        Escenario minimo = new GeneradorEscenarios(2026).Generar(int.MinValue);
        Escenario maximo = new GeneradorEscenarios(2026).Generar(int.MaxValue);

        Assert.Equal(int.MinValue, minimo.Identificador);
        Assert.Equal(int.MaxValue, maximo.Identificador);
        Assert.Equal(minimo.PrimerTramo.ValorTrafico, new GeneradorEscenarios(2026).Generar(int.MinValue).PrimerTramo.ValorTrafico);
        Assert.Equal(maximo.TercerTramo.ValorTrafico, new GeneradorEscenarios(2026).Generar(int.MaxValue).TercerTramo.ValorTrafico);
        Assert.InRange(minimo.SegundoTramo.ValorTrafico, 0, 99);
        Assert.InRange(maximo.SegundoTramo.ValorTrafico, 0, 99);
    }

    [Fact]
    public void GeneracionConcurrente_CoincideConLaGeneracionAislada()
    {
        const int semilla = -42;
        const int cantidad = 64;
        var obtenidos = new Escenario[cantidad];
        var generador = new GeneradorEscenarios(semilla);

        Parallel.For(0, cantidad, indice => obtenidos[indice] = generador.Generar(indice + 1));

        for (int indice = 0; indice < cantidad; indice++)
        {
            Escenario aislado = new GeneradorEscenarios(semilla).Generar(indice + 1);
            Assert.Equal(indice + 1, obtenidos[indice].Identificador);
            Assert.Equal(aislado.PrimerTramo.ValorTrafico, obtenidos[indice].PrimerTramo.ValorTrafico);
            Assert.Equal(aislado.SegundoTramo.ValorTrafico, obtenidos[indice].SegundoTramo.ValorTrafico);
            Assert.Equal(aislado.TercerTramo.ValorTrafico, obtenidos[indice].TercerTramo.ValorTrafico);
        }
    }
}
