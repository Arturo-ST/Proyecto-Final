using System.Collections.ObjectModel;

namespace SimuladorEntregas.Mediciones;

public sealed class ConfiguracionMedicion
{
    private ConfiguracionMedicion(string nombre, bool esSecuencial, int? gradoMaximoParalelismo, bool coincideConProcesadoresLogicos)
    {
        Nombre = nombre;
        EsSecuencial = esSecuencial;
        GradoMaximoParalelismo = gradoMaximoParalelismo;
        CoincideConProcesadoresLogicos = coincideConProcesadoresLogicos;
    }

    public string Nombre { get; }

    public bool EsSecuencial { get; }

    public int? GradoMaximoParalelismo { get; }

    public bool CoincideConProcesadoresLogicos { get; }

    public static ConfiguracionMedicion Secuencial()
    {
        return new ConfiguracionMedicion("Secuencial", esSecuencial: true, gradoMaximoParalelismo: null, coincideConProcesadoresLogicos: false);
    }

    public static ConfiguracionMedicion Paralela(int gradoMaximoParalelismo)
    {
        ValidarGrado(gradoMaximoParalelismo);
        return new ConfiguracionMedicion(Texto(gradoMaximoParalelismo, coincideConProcesadores: false), esSecuencial: false, gradoMaximoParalelismo, coincideConProcesadoresLogicos: false);
    }

    public static IReadOnlyList<ConfiguracionMedicion> CrearPlan(int procesadoresLogicos)
    {
        if (procesadoresLogicos < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(procesadoresLogicos),
                procesadoresLogicos,
                "La cantidad de procesadores lógicos debe ser positiva.");
        }

        var plan = new List<ConfiguracionMedicion> { Secuencial() };
        plan.Add(CrearParalela(1, procesadoresLogicos));
        plan.Add(CrearParalela(2, procesadoresLogicos));
        plan.Add(CrearParalela(4, procesadoresLogicos));

        if (procesadoresLogicos >= 8)
        {
            plan.Add(CrearParalela(8, procesadoresLogicos));
        }

        if (procesadoresLogicos is not 1 and not 2 and not 4 and not 8)
        {
            plan.Add(CrearParalela(procesadoresLogicos, procesadoresLogicos));
        }

        plan.Add(Paralela(-1));
        return new ReadOnlyCollection<ConfiguracionMedicion>(plan);
    }

    private static ConfiguracionMedicion CrearParalela(int grado, int procesadoresLogicos)
    {
        bool coincide = grado == procesadoresLogicos;
        return new ConfiguracionMedicion(Texto(grado, coincide), esSecuencial: false, grado, coincide);
    }

    private static void ValidarGrado(int gradoMaximoParalelismo)
    {
        if (gradoMaximoParalelismo == 0 || gradoMaximoParalelismo < -1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(gradoMaximoParalelismo),
                gradoMaximoParalelismo,
                "El grado máximo de paralelismo debe ser -1 o un entero positivo.");
        }
    }

    private static string Texto(int grado, bool coincideConProcesadores)
    {
        if (grado == -1)
        {
            return "Paralela, grado máximo -1 (predeterminado de .NET)";
        }

        string texto = $"Paralela, grado máximo {grado}";
        if (coincideConProcesadores)
        {
            texto += " (igual a Environment.ProcessorCount)";
        }

        return texto;
    }
}
