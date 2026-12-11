using SimuladorEntregas;

namespace SimuladorEntregas.Pruebas;

public class PruebaDeEstructura
{
    [Fact]
    public void ElEnsambladoPrincipal_TieneElNombreEsperado()
    {
        string? nombre = typeof(Programa).Assembly.GetName().Name;

        Assert.Equal("SimuladorEntregas", nombre);
    }
}
