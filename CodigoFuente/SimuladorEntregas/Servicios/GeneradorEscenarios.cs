using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Servicios;

/// <summary>
/// Crea escenarios reproducibles a partir de una semilla y del identificador de cada simulación.
/// Cada simulación construye su propio <see cref="Random"/>. No existe un generador compartido entre llamadas ni entre hilos.
/// </summary>
public sealed class GeneradorEscenarios
{
    public GeneradorEscenarios(int semilla)
    {
        Semilla = semilla;
    }

    public int Semilla { get; }

    /// <summary>
    /// Genera el escenario de una simulación. La misma semilla y el mismo identificador producen siempre el mismo resultado.
    /// </summary>
    public Escenario Generar(int identificador)
    {
        var aleatorio = new Random(DerivarSemilla(Semilla, identificador));
        int traficoPrimerTramo = aleatorio.Next(Tramo.ValorTraficoMinimo, Tramo.ValorTraficoMaximo + 1);
        int traficoSegundoTramo = aleatorio.Next(Tramo.ValorTraficoMinimo, Tramo.ValorTraficoMaximo + 1);
        int traficoTercerTramo = aleatorio.Next(Tramo.ValorTraficoMinimo, Tramo.ValorTraficoMaximo + 1);

        return Escenario.Crear(identificador, traficoPrimerTramo, traficoSegundoTramo, traficoTercerTramo);
    }

    /// <summary>
    /// Genera de antemano los escenarios con identificadores de 1 a <paramref name="cantidad"/>.
    /// </summary>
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

    /// <summary>
    /// Mezcla la semilla y el identificador con un cálculo fijo de 64 bits.
    /// No usa HashCode: ese valor cambia entre procesos y no serviría para repetir un escenario.
    /// </summary>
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
