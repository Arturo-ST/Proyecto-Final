using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime;

namespace SimuladorEntregas.Mediciones;

/// <summary>
/// Datos del equipo y del proceso en el momento de la medición.
/// Cada dato indica si salió de .NET, de un comando del sistema o si no pudo obtenerse.
/// </summary>
public sealed class InformacionEntorno
{
    public const string OrigenAutomatico = "Automático";
    public const string OrigenComando = "Comando del sistema";
    public const string OrigenNoDisponible = "No disponible";

    internal InformacionEntorno(IReadOnlyList<DatoEntorno> datos)
    {
        Datos = datos;
    }

    public IReadOnlyList<DatoEntorno> Datos { get; }

    public static InformacionEntorno Capturar(int semilla, int repeticiones)
    {
        var datos = new List<DatoEntorno>
        {
            Dato("Modelo del procesador", ConsultarProcesador(), OrigenComando),
            Dato("Núcleos físicos", ConsultarNucleosFisicos(), OrigenComando),
            Dato("Procesadores lógicos según el sistema", ConsultarProcesadoresLogicosDelSistema(), OrigenComando),
            Dato("Procesadores lógicos disponibles para .NET", Environment.ProcessorCount.ToString(CultureInfo.InvariantCulture), OrigenAutomatico),
            Dato("Memoria RAM instalada", ConsultarMemoria(), OrigenComando),
            Dato("Sistema operativo", System.Runtime.InteropServices.RuntimeInformation.OSDescription, OrigenAutomatico),
            Dato("Arquitectura del proceso", System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(), OrigenAutomatico),
            Dato("Versión del SDK de .NET", ConsultarSdk(), OrigenComando),
            Dato("Versión del runtime", System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription, OrigenAutomatico),
            Dato("Configuración de compilación", ConfiguracionDeCompilacion(), OrigenAutomatico),
            Dato("Depurador adjunto", Debugger.IsAttached ? "Sí" : "No", OrigenAutomatico),
            Dato("Frecuencia de Stopwatch", Stopwatch.Frequency.ToString(CultureInfo.InvariantCulture), OrigenAutomatico),
            Dato("Fecha y hora de ejecución", DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture), OrigenAutomatico),
            Dato("Semilla", semilla.ToString(CultureInfo.InvariantCulture), OrigenAutomatico),
            Dato("Repeticiones", repeticiones.ToString(CultureInfo.InvariantCulture), OrigenAutomatico),
            Dato("Modo del recolector de basura", DescribirRecolector(), OrigenAutomatico)
        };

        return new InformacionEntorno(new ReadOnlyCollection<DatoEntorno>(datos));
    }

    public static InformacionEntorno Omitida(int semilla, int repeticiones)
    {
        var datos = new List<DatoEntorno>
        {
            new("Captura del entorno", "Omitida en esta ejecución de prueba", OrigenNoDisponible),
            new("Semilla", semilla.ToString(CultureInfo.InvariantCulture), OrigenAutomatico),
            new("Repeticiones", repeticiones.ToString(CultureInfo.InvariantCulture), OrigenAutomatico)
        };

        return new InformacionEntorno(new ReadOnlyCollection<DatoEntorno>(datos));
    }

    private static DatoEntorno Dato(string nombre, string? valor, string origenSiHayValor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return new DatoEntorno(nombre, "No disponible", OrigenNoDisponible);
        }

        return new DatoEntorno(nombre, valor, origenSiHayValor);
    }

    private static string ConfiguracionDeCompilacion()
    {
#if DEBUG
        return "Debug";
#else
        return "Release";
#endif
    }

    private static string DescribirRecolector()
    {
        string modo = GCSettings.IsServerGC ? "Servidor" : "Estación de trabajo";
        return modo + ", latencia " + GCSettings.LatencyMode;
    }

    private static string? ConsultarProcesador()
    {
        return EjecutarPowerShell("(Get-CimInstance Win32_Processor | ForEach-Object { $_.Name.Trim() }) -join ' | '");
    }

    private static string? ConsultarNucleosFisicos()
    {
        return EjecutarPowerShell("(Get-CimInstance Win32_Processor | Measure-Object NumberOfCores -Sum).Sum");
    }

    private static string? ConsultarProcesadoresLogicosDelSistema()
    {
        return EjecutarPowerShell("(Get-CimInstance Win32_ComputerSystem).NumberOfLogicalProcessors");
    }

    private static string? ConsultarMemoria()
    {
        string? bytesTexto = EjecutarPowerShell("(Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory");
        if (!long.TryParse(bytesTexto, NumberStyles.Integer, CultureInfo.InvariantCulture, out long bytes) || bytes < 0)
        {
            return null;
        }

        double gibibytes = bytes / 1024d / 1024d / 1024d;
        return bytes.ToString(CultureInfo.InvariantCulture) + " bytes (" + gibibytes.ToString("G17", CultureInfo.InvariantCulture) + " GiB)";
    }

    private static string? ConsultarSdk()
    {
        return EjecutarProceso("dotnet", "--version");
    }

    private static string? EjecutarPowerShell(string comando)
    {
        return EjecutarProceso("powershell", "-NoProfile -Command \"" + comando + "\"");
    }

    /// <summary>
    /// Ejecuta un proceso auxiliar y devuelve su salida estándar, o nulo si no hay dato utilizable.
    /// Lee stdout y stderr a la vez: si una se llena y nadie la consume, el proceso se bloquea
    /// y el tiempo máximo no llega a evaluarse. Al agotar ese tiempo, el proceso se termina.
    /// Después hay otra espera, también acotada, para terminar de leer y liberar el proceso.
    /// Por eso el tiempo total del método puede superar el tiempo máximo indicado.
    /// </summary>
    internal static string? EjecutarProceso(string archivo, string argumentos, int tiempoMaximoMilisegundos = 20000)
    {
        if (tiempoMaximoMilisegundos < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(tiempoMaximoMilisegundos), tiempoMaximoMilisegundos, "El tiempo máximo debe ser positivo.");
        }

        Process? proceso = null;
        try
        {
            proceso = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = archivo,
                    Arguments = argumentos,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            if (!proceso.Start())
            {
                return null;
            }

            Task<string> salida = proceso.StandardOutput.ReadToEndAsync();
            Task<string> error = proceso.StandardError.ReadToEndAsync();
            if (!proceso.WaitForExit(tiempoMaximoMilisegundos))
            {
                TerminarProceso(proceso);
                EsperarLecturas(salida, error);
                return null;
            }

            if (!proceso.WaitForExit(EsperaDeLimpiezaMilisegundos))
            {
                TerminarProceso(proceso);
                EsperarLecturas(salida, error);
                return null;
            }

            if (!EsperarLecturas(salida, error) || proceso.ExitCode != 0)
            {
                return null;
            }

            string texto = salida.Result.Trim();
            return texto.Length == 0 ? null : texto;
        }
        catch (Exception excepcion) when (excepcion is InvalidOperationException or System.ComponentModel.Win32Exception or IOException)
        {
            if (proceso is not null)
            {
                TerminarProceso(proceso);
            }

            return null;
        }
        finally
        {
            proceso?.Dispose();
        }
    }

    private static void TerminarProceso(Process proceso)
    {
        try
        {
            if (!proceso.HasExited)
            {
                proceso.Kill(entireProcessTree: true);
            }
        }
        catch (Exception excepcion) when (excepcion is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
        {
        }
    }

    private const int EsperaDeLimpiezaMilisegundos = 2000;

    private static bool EsperarLecturas(Task salida, Task error)
    {
        try
        {
            return Task.WhenAll(salida, error).Wait(EsperaDeLimpiezaMilisegundos);
        }
        catch (AggregateException)
        {
            return false;
        }
    }
}

/// <summary>
/// Un dato del entorno y la vía por la que se obtuvo.
/// </summary>
public sealed class DatoEntorno
{
    public DatoEntorno(string nombre, string valor, string origen)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El dato debe tener un nombre.", nameof(nombre));
        }

        ArgumentNullException.ThrowIfNull(valor);
        ArgumentNullException.ThrowIfNull(origen);
        Nombre = nombre;
        Valor = valor;
        Origen = origen;
    }

    public string Nombre { get; }

    public string Valor { get; }

    public string Origen { get; }
}
