using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Servicios;

public sealed class GeneradorEscenarios
{
    public GeneradorEscenarios(int semilla)
    {
        Semilla = semilla;
    }

    public int Semilla { get; }

    public Escenario Generar(int identificador)
    {
        // Random propio de esta llamada. No se comparte entre hilos.
        var aleatorio = new Random(DerivarSemilla(Semilla, identificador));
        int traficoPrimerTramo = aleatorio.Next(Tramo.ValorTraficoMinimo, Tramo.ValorTraficoMaximo + 1);
        int traficoSegundoTramo = aleatorio.Next(Tramo.ValorTraficoMinimo, Tramo.ValorTraficoMaximo + 1);
        int traficoTercerTramo = aleatorio.Next(Tramo.ValorTraficoMinimo, Tramo.ValorTraficoMaximo + 1);

        return Escenario.Crear(identificador, traficoPrimerTramo, traficoSegundoTramo, traficoTercerTramo);
    }

    public IReadOnlyList<Escenario> GenerarTodos(int cantidad)
    {
        if (cantidad < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), cantidad, "La cantidad de escenarios no puede ser negativa.");
        }

        var escenarios = new List<Escenario>(cantidad);
        for (int identificador = 1; identificador <= cantidad; identificador++)
        {
            escenarios.Add(Generar(identificador));
        }

        return escenarios;
    }

    // HashCode cambia entre procesos y no serviría para repetir el escenario.
    private static int DerivarSemilla(int semilla, int identificador)
    {
        unchecked
        {
            ulong mezcla = (uint)semilla;
            mezcla = (mezcla << 32) | (uint)identificador;
            mezcla ^= mezcla >> 30;
            mezcla *= 0xBF58476D1CE4E5B9UL;
            mezcla ^= mezcla >> 27;
            mezcla *= 0x94D049BB133111EBUL;
            mezcla ^= mezcla >> 31;
            return (int)mezcla;
        }
    }
}
