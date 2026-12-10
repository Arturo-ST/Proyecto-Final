using System.Diagnostics;
using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Genera una lista y ejecuta las dos simulaciones sobre esa misma lista.
/// El cronómetro cubre solo Ejecutar. La generación y la validación quedan fuera.
/// </summary>
public sealed class EjecutorDeSimulacion
{
    private readonly SimulacionSecuencial _secuencial = new();
    private readonly SimulacionParalela _paralela = new();
    private readonly ValidadorResultados _validador = new();

    public PresentacionDeSimulacion Ejecutar(int cantidad, int semilla, int gradoMaximoParalelismo)
    {
        if (cantidad < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), cantidad, "La cantidad de entregas debe ser positiva.");
        }

        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(semilla).GenerarTodos(cantidad);

        var cronometro = Stopwatch.StartNew();
        ResultadoSimulacion secuencial = _secuencial.Ejecutar(escenarios);
        cronometro.Stop();
        double milisegundosSecuenciales = cronometro.Elapsed.TotalMilliseconds;

        cronometro.Restart();
        ResultadoSimulacion paralela = _paralela.Ejecutar(escenarios, gradoMaximoParalelismo);
        cronometro.Stop();
        double milisegundosParalelos = cronometro.Elapsed.TotalMilliseconds;

        ResultadoValidacion validacion = _validador.Comparar(secuencial, paralela);
        return new PresentacionDeSimulacion(
            cantidad,
            semilla,
            gradoMaximoParalelismo,
            secuencial,
            paralela,
            validacion,
            milisegundosSecuenciales,
            milisegundosParalelos);
    }
}
