using System.Collections.ObjectModel;

namespace SimuladorEntregas.Modelos;

/// <summary>
/// Informe de la comparación entre dos resultados de simulación.
/// La coincidencia se deduce de que no haya diferencias; no se guarda por separado.
/// </summary>
public sealed class ResultadoValidacion
{
    public ResultadoValidacion(int cantidadIndicadoresComparados, IEnumerable<DiferenciaResultado> diferencias)
    {
        ArgumentNullException.ThrowIfNull(diferencias);

        if (cantidadIndicadoresComparados < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cantidadIndicadoresComparados),
                cantidadIndicadoresComparados,
                "La cantidad de indicadores comparados no puede ser negativa.");
        }

        var copia = new List<DiferenciaResultado>();
        foreach (DiferenciaResultado diferencia in diferencias)
        {
            if (diferencia is null)
            {
                throw new ArgumentException("La colección de diferencias no puede contener elementos nulos.", nameof(diferencias));
            }

            copia.Add(diferencia);
        }

        if (copia.Count > cantidadIndicadoresComparados)
        {
            throw new ArgumentException("No puede haber más diferencias que indicadores comparados.");
        }

        CantidadIndicadoresComparados = cantidadIndicadoresComparados;
        Diferencias = new ReadOnlyCollection<DiferenciaResultado>(copia);
    }

    public int CantidadIndicadoresComparados { get; }

    public int CantidadDiferencias => Diferencias.Count;

    public bool Coinciden => CantidadDiferencias == 0;

    public IReadOnlyList<DiferenciaResultado> Diferencias { get; }
}
