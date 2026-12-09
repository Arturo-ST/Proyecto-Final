using SimuladorEntregas;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba que el proyecto principal queda referenciado por las pruebas.
/// </summary>
public class PruebaDeEstructura
{
    [Fact]
    public void ElEnsambladoPrincipal_TieneElNombreEsperado()
    {
        string? nombre = typeof(Programa).Assembly.GetName().Name;

        Assert.Equal("SimuladorEntregas", nombre);
    }
}
