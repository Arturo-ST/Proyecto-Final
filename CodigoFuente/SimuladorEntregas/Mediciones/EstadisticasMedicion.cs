using System.Collections.ObjectModel;

namespace SimuladorEntregas.Mediciones;

/// <summary>
/// Resumen de los tiempos de ejecución originales, en milisegundos.
/// La mediana es la medida principal. Los valores no se redondean antes de calcular.
/// </summary>
public sealed class EstadisticasMedicion
{
    public EstadisticasMedicion(IEnumerable<double> milisegundos)
    {
        ArgumentNullException.ThrowIfNull(milisegundos);

        var copia = new List<double>();
        foreach (double milisegundo in milisegundos)
        {
            if (double.IsNaN(milisegundo) || double.IsInfinity(milisegundo))
            {
                throw new ArgumentException("Un tiempo de ejecución no puede ser NaN ni infinito.", nameof(milisegundos));
            }

            if (milisegundo < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(milisegundos), milisegundo, "Un tiempo de ejecución no puede ser negativo.");
            }

            copia.Add(milisegundo);
        }

        if (copia.Count == 0)
        {
            throw new ArgumentException("Se necesita al menos un tiempo de ejecución.", nameof(milisegundos));
        }

        Mediciones = new ReadOnlyCollection<double>(copia);
        Mediana = CalcularMediana(copia);
    }

    public IReadOnlyList<double> Mediciones { get; }

    public int Cantidad => Mediciones.Count;

    public double Minimo => Mediciones.Min();

    public double Maximo => Mediciones.Max();

    public double Promedio => Mediciones.Average();

    public double Mediana { get; }

    private static double CalcularMediana(IReadOnlyList<double> valores)
    {
        var ordenados = new double[valores.Count];
        for (int indice = 0; indice < valores.Count; indice++)
        {
            ordenados[indice] = valores[indice];
        }

        Array.Sort(ordenados);
        int centro = ordenados.Length / 2;
        if (ordenados.Length % 2 == 1)
        {
            return ordenados[centro];
        }

        return (ordenados[centro - 1] + ordenados[centro]) / 2.0;
    }
}
