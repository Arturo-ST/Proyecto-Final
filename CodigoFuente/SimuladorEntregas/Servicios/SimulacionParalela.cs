using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Servicios;

public sealed class SimulacionParalela
{
    public ResultadoSimulacion Ejecutar(IReadOnlyList<Escenario> escenarios)
    {
        return Ejecutar(escenarios, gradoMaximoParalelismo: -1);
    }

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
        // El grado es un tope, no la cantidad de hilos que usará el proceso.
        var opciones = new ParallelOptions
        {
            MaxDegreeOfParallelism = gradoMaximoParalelismo
        };

        Parallel.For(
            0,
            escenarios.Count,
            opciones,
            () => new AcumuladorResultados(), // Cada partición acumula aparte, sin compartir estado.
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
                // Se combinan los acumuladores al finalizar cada partición.
                lock (sincronizacion)
                {
                    acumuladorGlobal.Combinar(acumuladorLocal);
                }
            });

        return acumuladorGlobal.CrearResultado();
    }
}
