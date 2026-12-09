using System.Collections.ObjectModel;
using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Mediciones;

/// <summary>
/// Discrepancia encontrada en el calentamiento o en una repetición medida.
/// La repetición es nula cuando el fallo ocurre en el calentamiento.
/// </summary>
public sealed class FalloValidacion
{
    public FalloValidacion(
        int cantidadEntregas,
        string configuracion,
        int? repeticion,
        string momento,
        IEnumerable<DiferenciaResultado> diferencias,
        bool cantidadCoincide)
    {
        if (string.IsNullOrWhiteSpace(configuracion))
        {
            throw new ArgumentException("La configuración debe tener un nombre.", nameof(configuracion));
        }

        if (string.IsNullOrWhiteSpace(momento))
        {
            throw new ArgumentException("El momento del fallo debe indicarse.", nameof(momento));
        }

        ArgumentNullException.ThrowIfNull(diferencias);

        var copia = new List<DiferenciaResultado>();
        foreach (DiferenciaResultado diferencia in diferencias)
        {
            if (diferencia is null)
            {
                throw new ArgumentException("La colección de diferencias no puede contener elementos nulos.", nameof(diferencias));
            }

            copia.Add(diferencia);
        }

        CantidadEntregas = cantidadEntregas;
        Configuracion = configuracion;
        Repeticion = repeticion;
        Momento = momento;
        Diferencias = new ReadOnlyCollection<DiferenciaResultado>(copia);
        CantidadCoincide = cantidadCoincide;
    }

    public int CantidadEntregas { get; }

    public string Configuracion { get; }

    public int? Repeticion { get; }

    public string Momento { get; }

    public IReadOnlyList<DiferenciaResultado> Diferencias { get; }

    public bool CantidadCoincide { get; }
}
