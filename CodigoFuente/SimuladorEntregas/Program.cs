using SimuladorEntregas.Mediciones;

namespace SimuladorEntregas;

/// <summary>
/// Punto de entrada del simulador de tiempos de entrega.
/// </summary>
public static class Programa
{
    /// <summary>
    /// Inicia la aplicación de consola.
    /// El argumento --medir ejecuta el experimento de rendimiento y escribe los CSV.
    /// </summary>
    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--medir")
        {
            Medir(args);
            return;
        }

        Console.WriteLine("Simulador de tiempos de entrega");
        Console.WriteLine("La medición de rendimiento está disponible con el argumento --medir. El informe final por consola todavía no está implementado.");
    }

    private static void Medir(string[] args)
    {
        string carpeta = args.Length >= 2
            ? args[1]
            : Path.Combine(Directory.GetCurrentDirectory(), "Documentacion", "Resultados");

        ResultadoExperimento experimento = new MedidorRendimiento().Medir([10_000, 100_000, 1_000_000]);
        string ruta = EscritorResultadosCsv.Escribir(carpeta, experimento);

        Console.WriteLine(experimento.ValidacionAprobada
            ? "Medición terminada. Validación aprobada."
            : "Medición interrumpida. La validación encontró diferencias.");
        Console.WriteLine(ruta);

        if (!experimento.ValidacionAprobada)
        {
            Environment.ExitCode = 1;
        }
    }
}
