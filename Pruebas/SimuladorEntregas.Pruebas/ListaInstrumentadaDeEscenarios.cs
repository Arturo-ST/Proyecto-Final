using System.Collections;
using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Lista de prueba que cuenta el acceso a cada posición.
/// El recorrido secuencial se observa por el enumerador y el paralelo por el indexador.
/// No forma parte del simulador: solo aporta evidencia de que cada índice se visita una vez.
/// </summary>
internal sealed class ListaInstrumentadaDeEscenarios : IReadOnlyList<Escenario>
{
    private readonly Escenario[] _escenarios;
    private readonly int[] _accesosPorIndice;

    public ListaInstrumentadaDeEscenarios(IReadOnlyList<Escenario> origen)
    {
        ArgumentNullException.ThrowIfNull(origen);

        _escenarios = new Escenario[origen.Count];
        for (int indice = 0; indice < origen.Count; indice++)
        {
            _escenarios[indice] = origen[indice];
        }

        _accesosPorIndice = new int[_escenarios.Length];
    }

    public int Count => _escenarios.Length;

    public Escenario this[int indice]
    {
        get
        {
            Interlocked.Increment(ref _accesosPorIndice[indice]);
            return _escenarios[indice];
        }
    }

    public int ObtenerAccesos(int indice)
    {
        return Volatile.Read(ref _accesosPorIndice[indice]);
    }

    public IEnumerator<Escenario> GetEnumerator()
    {
        for (int indice = 0; indice < _escenarios.Length; indice++)
        {
            Interlocked.Increment(ref _accesosPorIndice[indice]);
            yield return _escenarios[indice];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
