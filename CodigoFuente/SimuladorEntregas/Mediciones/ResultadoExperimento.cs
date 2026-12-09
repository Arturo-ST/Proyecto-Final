using System.Collections.ObjectModel;

namespace SimuladorEntregas.Mediciones;

/// <summary>
/// Resultado de medir uno o varios tamaños con la misma semilla y el mismo plan.
/// </summary>
public sealed class ResultadoExperimento
{
    public const string DescripcionDelOrden =
        "Cada tamaño se procesa por separado. Hay tantas rondas como repeticiones. " +
        "En la ronda r, contada desde cero, la primera configuración es la de índice r módulo la cantidad de configuraciones, " +
        "y las demás siguen en orden cíclico. En cada ronda cada configuración se ejecuta una vez y ninguna comparte el cronómetro con otra. " +
        "El calentamiento queda fuera de las rondas y fuera de las estadísticas.";

    public ResultadoExperimento(
        InformacionEntorno entorno,
        int semilla,
        int repeticiones,
        IEnumerable<ResultadoMedicion> mediciones,
        IEnumerable<FalloValidacion> fallos)
    {
        ArgumentNullException.ThrowIfNull(entorno);
        ArgumentNullException.ThrowIfNull(mediciones);
        ArgumentNullException.ThrowIfNull(fallos);

        if (repeticiones < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(repeticiones), repeticiones, "Las repeticiones deben ser al menos una.");
        }

        Entorno = entorno;
        Semilla = semilla;
        Repeticiones = repeticiones;

        var copiaMediciones = new List<ResultadoMedicion>();
        foreach (ResultadoMedicion medicion in mediciones)
        {
            if (medicion is null)
            {
                throw new ArgumentException("La colección de mediciones no puede contener elementos nulos.", nameof(mediciones));
            }

            copiaMediciones.Add(medicion);
        }

        var copiaFallos = new List<FalloValidacion>();
        foreach (FalloValidacion fallo in fallos)
        {
            if (fallo is null)
            {
                throw new ArgumentException("La colección de fallos no puede contener elementos nulos.", nameof(fallos));
            }

            copiaFallos.Add(fallo);
        }

        Mediciones = new ReadOnlyCollection<ResultadoMedicion>(copiaMediciones);
        Fallos = new ReadOnlyCollection<FalloValidacion>(copiaFallos);
    }

    public InformacionEntorno Entorno { get; }

    public int Semilla { get; }

    public int Repeticiones { get; }

    public IReadOnlyList<ResultadoMedicion> Mediciones { get; }

    public IReadOnlyList<FalloValidacion> Fallos { get; }

    public bool ValidacionAprobada => Fallos.Count == 0;
}
