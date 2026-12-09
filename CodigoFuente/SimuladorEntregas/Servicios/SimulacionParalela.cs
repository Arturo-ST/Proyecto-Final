using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Servicios;

/// <summary>
/// Reparte entregas ya generadas entre trabajadores de .NET y reduce sus totales al terminar.
/// El grado máximo de paralelismo limita cuántos trabajadores pueden avanzar a la vez;
/// no indica cuántos hilos llegará a usar el proceso.
/// </summary>
public sealed class SimulacionParalela
{
    /// <summary>
    /// Procesa la lista con el grado máximo predeterminado de .NET.
    /// </summary>
    public ResultadoSimulacion Ejecutar(IReadOnlyList<Escenario> escenarios)
    {
        return Ejecutar(escenarios, gradoMaximoParalelismo: -1);
    }

    /// <summary>
    /// Procesa la lista. El valor -1 conserva el comportamiento predeterminado.
    /// Un entero positivo fija el máximo de trabajadores concurrentes.
    /// </summary>
    public ResultadoSimulacion Ejecutar(IReadOnlyList<Escenario> escenarios, int gradoMaximoParalelismo)
    {
        ArgumentNullException.ThrowIfNull(escenarios);

        if (gradoMaximoParalelismo == 0 || gradoMaximoParalelismo < -1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(gradoMaximoParalelismo),
                gradoMaximoParalelismo,
                "El grado máximo de paralelismo debe ser -1 o un entero positivo.");
        }

        var acumuladorGlobal = new AcumuladorResultados();
        object sincronizacion = new();
        var opciones = new ParallelOptions
        {
            MaxDegreeOfParallelism = gradoMaximoParalelismo
        };

        Parallel.For(
            0,
            escenarios.Count,
            opciones,
            () => new AcumuladorResultados(),
            (indice, _, acumuladorLocal) =>
            {
                Escenario escenario = escenarios[indice];
                if (escenario is null)
                {
                    throw new ArgumentException("La lista de escenarios no puede contener elementos nulos.", nameof(escenarios));
                }

                acumuladorLocal.Agregar(escenario.CalcularResultado());
                return acumuladorLocal;
            },
            acumuladorLocal =>
            {
                lock (sincronizacion)
                {
                    acumuladorGlobal.Combinar(acumuladorLocal);
                }
            });

        return acumuladorGlobal.CrearResultado();
    }
}
