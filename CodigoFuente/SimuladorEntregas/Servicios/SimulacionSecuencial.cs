using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Servicios;

/// <summary>
/// Recorre escenarios ya generados, uno después de otro, y devuelve sus indicadores.
/// </summary>
public sealed class SimulacionSecuencial
{
    /// <summary>
    /// Procesa la lista recibida. No crea escenarios ni consulta una semilla.
    /// </summary>
    public ResultadoSimulacion Ejecutar(IReadOnlyList<Escenario> escenarios)
    {
        ArgumentNullException.ThrowIfNull(escenarios);

        var acumulador = new AcumuladorResultados();

        foreach (Escenario escenario in escenarios)
        {
            if (escenario is null)
            {
                throw new ArgumentException("La lista de escenarios no puede contener elementos nulos.", nameof(escenarios));
            }

            acumulador.Agregar(escenario.CalcularResultado());
        }

        return acumulador.CrearResultado();
    }
}
