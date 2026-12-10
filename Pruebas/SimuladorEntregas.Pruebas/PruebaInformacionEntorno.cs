using System.Diagnostics;
using SimuladorEntregas.Mediciones;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// En Windows el intérprete es cmd.exe. En otros sistemas es /bin/sh, cuando ese archivo existe.
/// No dependen de PowerShell, del modelo del procesador ni de una cantidad concreta de núcleos.
/// El techo de la prueba de tiempo incluye la espera de las lecturas y la limpieza.
/// Ese techo no es el tiempo máximo pedido al proceso, y no mide el simulador.
/// </summary>
public class PruebaInformacionEntorno
{
    [Fact]
    public void ComandoBreve_DevuelveLaSalidaRecortada()
    {
        (string archivo, string argumentos) = ExigirInterprete("/c echo hola", "-c \"echo hola\"");

        string? salida = InformacionEntorno.EjecutarProceso(archivo, argumentos, 5000);

        Assert.Equal("hola", salida);
    }

    [Fact]
    public void CodigoDeSalidaDistintoDeCero_DevuelveNulo()
    {
        (string archivo, string argumentos) = ExigirInterprete("/c exit 3", "-c \"exit 3\"");

        Assert.Null(InformacionEntorno.EjecutarProceso(archivo, argumentos, 5000));
    }

    [Fact]
    public void EjecutableInexistente_DevuelveNulo()
    {
        Assert.Null(InformacionEntorno.EjecutarProceso("programa-inexistente-simulador.exe", string.Empty, 2000));
    }

    [Fact]
    public void TiempoMaximo_TerminaSinEsperarAQueElProcesoAcabePorSuCuenta()
    {
        (string archivo, string argumentos) = ExigirInterprete(
            "/c ping -n 40 127.0.0.1",
            "-c \"sleep 30\"");
        var reloj = Stopwatch.StartNew();
        string? salida = InformacionEntorno.EjecutarProceso(archivo, argumentos, 400);
        reloj.Stop();

        Assert.Null(salida);
        Assert.True(
            reloj.Elapsed < TimeSpan.FromSeconds(8),
            "Ocho segundos es un techo holgado: suma el tiempo máximo, la espera de las lecturas y la limpieza.");
    }

    [Fact]
    public void SalidaDeErrorAbundante_NoImpideLeerLaSalidaEstandar()
    {
        (string archivo, string argumentos) = ExigirInterprete(
            "/c \"(for /L %i in (1,1,4000) do @echo x 1>&2) & echo resultado\"",
            "-c \"i=0; while [ $i -lt 4000 ]; do echo x >&2; i=$((i+1)); done; echo resultado\"");

        string? salida = InformacionEntorno.EjecutarProceso(archivo, argumentos, 15000);

        Assert.Equal("resultado", salida);
    }

    [Fact]
    public void DatoNoDisponible_ConservaEseTexto()
    {
        InformacionEntorno entorno = InformacionEntorno.Omitida(2026, 5);

        Assert.Contains(entorno.Datos, dato => dato.Origen == InformacionEntorno.OrigenNoDisponible && dato.Valor.Contains("Omitida", StringComparison.Ordinal));
        Assert.Contains(entorno.Datos, dato => dato.Nombre == "Semilla" && dato.Valor == "2026" && dato.Origen == InformacionEntorno.OrigenAutomatico);
        Assert.Contains(entorno.Datos, dato => dato.Nombre == "Repeticiones" && dato.Valor == "5");
    }

    [Fact]
    public void TiempoMaximoNoPositivo_SeRechaza()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => InformacionEntorno.EjecutarProceso("proceso", string.Empty, 0));
    }

    private static (string Archivo, string Argumentos) ExigirInterprete(string argumentosWindows, string argumentosUnix)
    {
        if (OperatingSystem.IsWindows())
        {
            string cmd = Path.Combine(Environment.SystemDirectory, "cmd.exe");
            Assert.True(File.Exists(cmd), "Esta prueba necesita cmd.exe, que forma parte de Windows.");
            return (cmd, argumentosWindows);
        }

        const string sh = "/bin/sh";
        Assert.True(File.Exists(sh), "Esta prueba necesita /bin/sh en un sistema que no es Windows.");
        return (sh, argumentosUnix);
    }
}
