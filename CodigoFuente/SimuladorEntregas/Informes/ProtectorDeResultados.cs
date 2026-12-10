using System.Globalization;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Decide dónde pueden escribirse CSV nuevos sin tocar los resultados históricos.
/// </summary>
public static class ProtectorDeResultados
{
    public const string NombreMediciones = "mediciones.csv";
    public const string NombreEntorno = "entorno.csv";
    public const string NombreFallos = "fallos-validacion.csv";

    public static string CarpetaHistorica(string directorioDeTrabajo)
    {
        return Path.GetFullPath(Path.Combine(directorioDeTrabajo, "Documentacion", "Resultados"));
    }

    public static bool EsCarpetaHistorica(string carpeta, string directorioDeTrabajo)
    {
        string baseDir = Path.GetFullPath(directorioDeTrabajo);
        string candidata = Path.GetFullPath(carpeta, baseDir);
        return RutasIguales(candidata, CarpetaHistorica(baseDir));
    }

    public static bool ContieneResultados(string carpeta)
    {
        if (!Directory.Exists(carpeta))
        {
            return false;
        }

        return File.Exists(Path.Combine(carpeta, NombreMediciones))
            || File.Exists(Path.Combine(carpeta, NombreEntorno))
            || File.Exists(Path.Combine(carpeta, NombreFallos));
    }

    /// <summary>
    /// Sin carpeta pedida, elige una subcarpeta nueva por fecha y hora.
    /// Rechaza la carpeta histórica y cualquier destino que ya tenga CSV de resultados.
    /// </summary>
    public static DestinoDeResultados Resolver(string? carpetaPedida, string directorioDeTrabajo, DateTimeOffset momento)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directorioDeTrabajo);
        string baseDir = Path.GetFullPath(directorioDeTrabajo);

        if (string.IsNullOrWhiteSpace(carpetaPedida))
        {
            return DestinoDeResultados.Aceptar(CarpetaNueva(baseDir, momento));
        }

        if (carpetaPedida.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
        {
            throw new ArgumentException("La ruta contiene caracteres no válidos.");
        }

        string completa = Path.GetFullPath(carpetaPedida, baseDir);
        if (EsCarpetaHistorica(completa, baseDir))
        {
            return DestinoDeResultados.Rechazar(
                "No se escribieron resultados. La carpeta Documentacion/Resultados conserva los CSV históricos y no se modifica.");
        }

        if (File.Exists(completa))
        {
            return DestinoDeResultados.Rechazar(
                "No se escribieron resultados. El destino indicado no es una carpeta.");
        }

        if (ContieneResultados(completa))
        {
            return DestinoDeResultados.Rechazar(
                "No se escribieron resultados. La carpeta ya contiene mediciones y no se sobrescriben.");
        }

        return DestinoDeResultados.Aceptar(completa);
    }

    public static string CarpetaNueva(string directorioDeTrabajo, DateTimeOffset momento)
    {
        string raiz = Path.Combine(CarpetaHistorica(directorioDeTrabajo), "ejecuciones");
        string nombre = momento.ToString("yyyy-MM-dd_HH-mm-ss-fff", CultureInfo.InvariantCulture);
        string candidata = Path.Combine(raiz, nombre);
        int sufijo = 2;
        while (ContieneResultados(candidata))
        {
            candidata = Path.Combine(raiz, nombre + "-" + sufijo.ToString(CultureInfo.InvariantCulture));
            sufijo++;
        }

        return candidata;
    }

    private static bool RutasIguales(string izquierda, string derecha)
    {
        string una = Path.GetFullPath(izquierda).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string otra = Path.GetFullPath(derecha).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return string.Equals(una, otra, StringComparison.OrdinalIgnoreCase);
    }
}
