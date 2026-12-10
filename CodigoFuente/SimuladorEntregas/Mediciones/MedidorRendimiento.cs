using System.Diagnostics;
using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Mediciones;

/// <summary>
/// Mide el tiempo computacional de Ejecutar. No mide la duración simulada de las entregas.
/// El cronómetro empieza justo antes de Ejecutar y se detiene justo después de recibir el resultado.
/// El calentamiento, la generación, la validación y las estadísticas quedan fuera de ese intervalo.
/// </summary>
public sealed class MedidorRendimiento
{
    public const int SemillaDeReferencia = 2026;
    public const int RepeticionesDelExperimento = 5;

    private readonly SimulacionSecuencial _secuencial = new();
    private readonly SimulacionParalela _paralela = new();
    private readonly ValidadorResultados _validador = new();

    public ResultadoExperimento Medir(
        IReadOnlyList<int> cantidades,
        int repeticiones = RepeticionesDelExperimento,
        int semilla = SemillaDeReferencia,
        IReadOnlyList<ConfiguracionMedicion>? configuraciones = null,
        Func<double>? duracionControlada = null,
        bool capturarEntorno = true,
        Func<ConfiguracionMedicion, IReadOnlyList<Escenario>, ResultadoSimulacion>? ejecutarControlado = null)
    {
        ArgumentNullException.ThrowIfNull(cantidades);

        if (repeticiones < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(repeticiones), repeticiones, "Las repeticiones deben ser al menos una.");
        }

        if (cantidades.Count == 0)
        {
            throw new ArgumentException("Se necesita al menos un tamaño de simulación.", nameof(cantidades));
        }

        IReadOnlyList<ConfiguracionMedicion> plan = configuraciones ?? ConfiguracionMedicion.CrearPlan(Environment.ProcessorCount);
        ExigirPlanValido(plan);

        foreach (int cantidad in cantidades)
        {
            if (cantidad < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidades), cantidad, "La cantidad de entregas no puede ser negativa.");
            }
        }

        InformacionEntorno entorno = capturarEntorno
            ? InformacionEntorno.Capturar(semilla, repeticiones)
            : InformacionEntorno.Omitida(semilla, repeticiones);

        var mediciones = new List<ResultadoMedicion>();
        var fallos = new List<FalloValidacion>();

        foreach (int cantidad in cantidades)
        {
            if (!MedirTamano(cantidad, semilla, repeticiones, plan, duracionControlada, ejecutarControlado, mediciones, fallos))
            {
                break;
            }
        }

        return new ResultadoExperimento(entorno, semilla, repeticiones, mediciones, fallos);
    }

    private bool MedirTamano(
        int cantidad,
        int semilla,
        int repeticiones,
        IReadOnlyList<ConfiguracionMedicion> plan,
        Func<double>? duracionControlada,
        Func<ConfiguracionMedicion, IReadOnlyList<Escenario>, ResultadoSimulacion>? ejecutarControlado,
        List<ResultadoMedicion> mediciones,
        List<FalloValidacion> fallos)
    {
        IReadOnlyList<Escenario> escenarios = new GeneradorEscenarios(semilla).GenerarTodos(cantidad);
        ResultadoSimulacion referencia = _secuencial.Ejecutar(escenarios);
        if (!RegistrarSiFalla(referencia, referencia, cantidad, ConfiguracionMedicion.Secuencial(), repeticion: null, "Calentamiento", fallos))
        {
            return false;
        }

        foreach (ConfiguracionMedicion configuracion in plan)
        {
            if (configuracion.EsSecuencial)
            {
                continue;
            }

            ResultadoSimulacion calentamiento = Ejecutar(configuracion, escenarios, ejecutarControlado);
            if (!RegistrarSiFalla(referencia, calentamiento, cantidad, configuracion, repeticion: null, "Calentamiento", fallos))
            {
                return false;
            }
        }

        var muestras = new List<double>[plan.Count];
        for (int indice = 0; indice < plan.Count; indice++)
        {
            muestras[indice] = new List<double>(repeticiones);
        }

        for (int ronda = 0; ronda < repeticiones; ronda++)
        {
            foreach (int indice in PosicionesDeRonda(plan.Count, ronda))
            {
                ConfiguracionMedicion configuracion = plan[indice];
                ResultadoSimulacion resultado = MedirEjecucion(configuracion, escenarios, duracionControlada, ejecutarControlado, out double milisegundos);
                if (!RegistrarSiFalla(referencia, resultado, cantidad, configuracion, ronda + 1, "Medición", fallos))
                {
                    return false;
                }

                muestras[indice].Add(milisegundos);
            }
        }

        int indiceSecuencial = IndiceSecuencial(plan);
        var estadisticasSecuencial = new EstadisticasMedicion(muestras[indiceSecuencial]);
        double medianaSecuencial = estadisticasSecuencial.Mediana;

        for (int indice = 0; indice < plan.Count; indice++)
        {
            var estadisticas = indice == indiceSecuencial
                ? estadisticasSecuencial
                : new EstadisticasMedicion(muestras[indice]);

            mediciones.Add(ResultadoMedicion.Crear(
                cantidad,
                plan[indice],
                estadisticas,
                medianaSecuencial,
                validacionAprobada: true,
                diferencias: null));
        }

        return true;
    }

    private bool RegistrarSiFalla(
        ResultadoSimulacion referencia,
        ResultadoSimulacion obtenido,
        int cantidad,
        ConfiguracionMedicion configuracion,
        int? repeticion,
        string momento,
        List<FalloValidacion> fallos)
    {
        ResultadoValidacion validacion = _validador.Comparar(referencia, obtenido);
        bool cantidadCoincide = obtenido.CantidadEntregas == cantidad;
        if (validacion.Coinciden && cantidadCoincide)
        {
            return true;
        }

        fallos.Add(new FalloValidacion(cantidad, configuracion.Nombre, repeticion, momento, validacion.Diferencias, cantidadCoincide));
        return false;
    }

    private ResultadoSimulacion MedirEjecucion(
        ConfiguracionMedicion configuracion,
        IReadOnlyList<Escenario> escenarios,
        Func<double>? duracionControlada,
        Func<ConfiguracionMedicion, IReadOnlyList<Escenario>, ResultadoSimulacion>? ejecutarControlado,
        out double milisegundos)
    {
        if (duracionControlada is not null)
        {
            ResultadoSimulacion controlado = Ejecutar(configuracion, escenarios, ejecutarControlado);
            milisegundos = duracionControlada();
            return controlado;
        }

        var reloj = Stopwatch.StartNew();
        ResultadoSimulacion resultado = Ejecutar(configuracion, escenarios, ejecutarControlado);
        reloj.Stop();
        milisegundos = reloj.Elapsed.TotalMilliseconds;
        return resultado;
    }

    /// <summary>
    /// El delegado existe para que una prueba sustituya el resultado sin alterar los algoritmos.
    /// La aplicación lo deja en nulo y usa las simulaciones reales.
    /// </summary>
    private ResultadoSimulacion Ejecutar(
        ConfiguracionMedicion configuracion,
        IReadOnlyList<Escenario> escenarios,
        Func<ConfiguracionMedicion, IReadOnlyList<Escenario>, ResultadoSimulacion>? ejecutarControlado)
    {
        if (ejecutarControlado is not null)
        {
            return ejecutarControlado(configuracion, escenarios);
        }

        if (configuracion.EsSecuencial)
        {
            return _secuencial.Ejecutar(escenarios);
        }

        return _paralela.Ejecutar(escenarios, configuracion.GradoMaximoParalelismo!.Value);
    }

    private static void ExigirPlanValido(IReadOnlyList<ConfiguracionMedicion> plan)
    {
        for (int indice = 0; indice < plan.Count; indice++)
        {
            if (plan[indice] is null)
            {
                throw new ArgumentException("El plan no puede contener configuraciones nulas.", "configuraciones");
            }
        }

        if (plan.Count == 0 || plan.Count(configuracion => configuracion.EsSecuencial) != 1)
        {
            throw new ArgumentException("El plan debe incluir exactamente una configuración secuencial.", "configuraciones");
        }
    }

    /// <summary>
    /// Cada posición del plan tiene su propia lista de muestras.
    /// Repetir la misma instancia no mezcla esas listas. Dos instancias distintas del mismo grado siguen siendo dos filas.
    /// </summary>
    private static int[] PosicionesDeRonda(int cantidad, int ronda)
    {
        int inicio = ronda % cantidad;
        var posiciones = new int[cantidad];
        for (int desplazamiento = 0; desplazamiento < cantidad; desplazamiento++)
        {
            posiciones[desplazamiento] = (inicio + desplazamiento) % cantidad;
        }

        return posiciones;
    }

    private static int IndiceSecuencial(IReadOnlyList<ConfiguracionMedicion> plan)
    {
        for (int indice = 0; indice < plan.Count; indice++)
        {
            if (plan[indice].EsSecuencial)
            {
                return indice;
            }
        }

        throw new InvalidOperationException("El plan no tiene configuración secuencial.");
    }
}
