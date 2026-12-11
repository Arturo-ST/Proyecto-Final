using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Servicios;

public sealed class SimulacionSecuencial
{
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
