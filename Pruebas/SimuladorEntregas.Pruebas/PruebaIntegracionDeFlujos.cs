using SimuladorEntregas.Informes;
using SimuladorEntregas.Mediciones;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Une las piezas ya probadas por separado: una simulación presentada y un experimento exportado.
/// Los tamaños son pequeños y no repiten el experimento oficial ni las demostraciones de consola.
/// </summary>
public class PruebaIntegracionDeFlujos
{
    [Fact]
    public void SimulacionPequena_GeneraRecorreValidaYPresenta()
    {
        PresentacionDeSimulacion presentacion = new EjecutorDeSimulacion().Ejecutar(12, 2026, 2);
        var salida = new StringWriter();

        InformeSimulacion.Escribir(salida, presentacion);
        string texto = salida.ToString();

        Assert.Equal(12, presentacion.Secuencial.CantidadEntregas);
        Assert.Equal(12, presentacion.Paralela.CantidadEntregas);
        Assert.True(presentacion.Validacion.Coinciden);
        Assert.True(presentacion.PublicarComparacionDeRendimiento);
        Assert.Contains("Aprobada", texto, StringComparison.Ordinal);
        Assert.Contains("Medición individual de demostración", texto, StringComparison.Ordinal);
        Assert.Contains("12", texto, StringComparison.Ordinal);
    }

    [Fact]
    public void ExperimentoPequeno_MideValidaInformaYExporta()
    {
        string temporal = Path.Combine(Path.GetTempPath(), "simulador-flujo-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporal);
        try
        {
            var plan = new[]
            {
                ConfiguracionMedicion.Secuencial(),
                ConfiguracionMedicion.Paralela(1)
            };
            ResultadoExperimento experimento = new MedidorRendimiento().Medir(
                [6],
                repeticiones: 1,
                semilla: 2026,
                configuraciones: plan,
                capturarEntorno: false);
            var salida = new StringWriter();

            InformeRendimiento.Escribir(salida, experimento);
            string ruta = EscritorResultadosCsv.Escribir(temporal, experimento);
            string texto = salida.ToString();
            string csv = File.ReadAllText(ruta);

            Assert.True(experimento.ValidacionAprobada);
            Assert.Empty(experimento.Fallos);
            Assert.Contains("Tamaño: 6 entregas", texto, StringComparison.Ordinal);
            Assert.Contains("Validación del experimento: Aprobada", texto, StringComparison.Ordinal);
            Assert.Contains("Medicion1Ms", csv, StringComparison.Ordinal);
            Assert.Contains("Secuencial", csv, StringComparison.Ordinal);
            Assert.Contains("Aprobada", csv, StringComparison.Ordinal);
            Assert.True(File.Exists(Path.Combine(temporal, "entorno.csv")));
            Assert.False(File.Exists(Path.Combine(temporal, "fallos-validacion.csv")));
            Assert.Equal(1, File.ReadAllLines(Path.Combine(temporal, "entorno.csv")).Count(linea => linea.StartsWith("Semilla,", StringComparison.Ordinal)));
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }
}
