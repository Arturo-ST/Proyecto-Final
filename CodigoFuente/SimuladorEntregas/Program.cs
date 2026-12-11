using System.Text;
using SimuladorEntregas.Informes;

namespace SimuladorEntregas;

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
