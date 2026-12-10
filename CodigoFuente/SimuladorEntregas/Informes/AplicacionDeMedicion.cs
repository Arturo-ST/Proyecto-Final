using SimuladorEntregas.Mediciones;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Ejecuta el argumento --medir y guarda el experimento fuera de los CSV históricos.
/// </summary>
public static class AplicacionDeMedicion
{
    public static int Ejecutar(
        string[] args,
        TextWriter salida,
        string directorioDeTrabajo,
        Func<ResultadoExperimento>? medir = null,
        DateTimeOffset? momento = null,
        Func<string?, string, DateTimeOffset, DestinoDeResultados>? resolver = null,
        Func<string, ResultadoExperimento, string>? escribir = null)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(salida);

        string? pedida = args.Length >= 2 ? args[1] : null;
        DestinoDeResultados destino;
        try
        {
            Func<string?, string, DateTimeOffset, DestinoDeResultados> resolverDestino = resolver ?? ProtectorDeResultados.Resolver;
            destino = resolverDestino(pedida, directorioDeTrabajo, momento ?? DateTimeOffset.Now);
        }
        catch (Exception excepcion) when (excepcion is IOException
            or UnauthorizedAccessException
            or ArgumentException
            or NotSupportedException)
        {
            salida.WriteLine("No se pudo resolver la carpeta de destino. " + excepcion.Message);
            return 1;
        }

        if (!destino.Aceptado)
        {
            salida.WriteLine(destino.Mensaje);
            return 1;
        }

        salida.WriteLine("Los resultados se guardarán en una carpeta que no sustituye a Documentacion/Resultados.");
        salida.WriteLine(destino.Carpeta);

        ResultadoExperimento experimento = medir is null
            ? new MedidorRendimiento().Medir(ParametrosDeConsola.TamanosOficiales)
            : medir();

        if (!Guardar(destino.Carpeta, experimento, directorioDeTrabajo, salida, out string? ruta, escribir))
        {
            return 1;
        }

        InformeRendimiento.Escribir(salida, experimento);
        salida.WriteLine(experimento.ValidacionAprobada
            ? "Medición terminada. Validación aprobada."
            : "Medición interrumpida. La validación encontró diferencias.");
        salida.WriteLine(ruta);
        return experimento.ValidacionAprobada ? 0 : 1;
    }

    public static bool Guardar(
        string carpeta,
        ResultadoExperimento experimento,
        string directorioDeTrabajo,
        TextWriter salida,
        out string? ruta,
        Func<string, ResultadoExperimento, string>? escribir = null)
    {
        ArgumentNullException.ThrowIfNull(experimento);
        ArgumentNullException.ThrowIfNull(salida);
        ruta = null;

        try
        {
            if (ProtectorDeResultados.EsCarpetaHistorica(carpeta, directorioDeTrabajo))
            {
                salida.WriteLine("No se escribieron resultados. La carpeta Documentacion/Resultados conserva los CSV históricos y no se modifica.");
                return false;
            }

            if (ProtectorDeResultados.ContieneResultados(carpeta))
            {
                salida.WriteLine("No se escribieron resultados. La carpeta ya contiene mediciones y no se sobrescriben.");
                return false;
            }

            ruta = escribir is null
                ? EscritorResultadosCsv.Escribir(carpeta, experimento)
                : escribir(carpeta, experimento);
            return true;
        }
        catch (Exception excepcion) when (excepcion is IOException
            or UnauthorizedAccessException
            or ArgumentException
            or NotSupportedException)
        {
            salida.WriteLine("No se pudieron escribir los resultados. " + excepcion.Message);
            ruta = null;
            return false;
        }
    }
}
