using System.Text;
using SimuladorEntregas.Informes;

namespace SimuladorEntregas;

/// <summary>
/// Punto de entrada del simulador de tiempos de entrega.
/// Sin argumentos abre el menú. El argumento --medir ejecuta el experimento y escribe CSV en una carpeta nueva.
/// </summary>
public static class Programa
{
    public static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        if (args.Length > 0 && args[0] == "--medir")
        {
            Environment.ExitCode = AplicacionDeMedicion.Ejecutar(args, Console.Out, Directory.GetCurrentDirectory());
            return;
        }

        new MenuConsola(Console.In, Console.Out).Ejecutar();
    }
}
