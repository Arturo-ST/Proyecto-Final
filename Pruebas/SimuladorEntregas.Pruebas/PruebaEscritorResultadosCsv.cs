using System.Globalization;
using System.Text;
using SimuladorEntregas.Mediciones;
using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba el texto de los CSV. La protección contra reemplazo, la escritura parcial
/// y las excepciones de permisos ya están cubiertas al llamar al escritor desde las pruebas de presentación.
/// </summary>
public class PruebaEscritorResultadosCsv
{
    [Fact]
    public void Mediciones_ConservanColumnasMuestrasYCultura()
    {
        CultureInfo anterior = CultureInfo.CurrentCulture;
        string temporal = DirectorioTemporal();
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            string promedio = new EstadisticasMedicion([1234.5, 1, 4, 2, 3]).Promedio.ToString("G17", CultureInfo.InvariantCulture);
            string ruta = EscritorResultadosCsv.Escribir(temporal, ExperimentoDeMuestra());
            List<List<string>> filas = Registros(File.ReadAllText(ruta));
            List<string> encabezado = filas[0];
            List<string> secuencial = filas[1];
            List<string> paralela = filas[2];

            Assert.Equal(16, encabezado.Count);
            Assert.Equal(
                ["CantidadEntregas", "Configuracion", "GradoMaximoParalelismo", "Medicion1Ms", "Medicion2Ms", "Medicion3Ms", "Medicion4Ms", "Medicion5Ms", "MedianaMs", "PromedioMs", "MinimoMs", "MaximoMs", "Speedup", "EficienciaNominal", "ReduccionPorcentual", "Validacion"],
                encabezado);
            Assert.Equal(3, filas.Count);
            Assert.Equal(["10", "Secuencial", "No aplicable", "1234.5", "1", "4", "2", "3", "3", promedio, "1", "1234.5", "Referencia", "No aplicable", "Referencia", "Aprobada"], secuencial);
            Assert.Equal("No aplicable", paralela[12]);
            Assert.Equal("No aplicable", paralela[13]);
            Assert.Equal("100", paralela[14]);
            Assert.Equal("Aprobada", paralela[15]);
            Assert.DoesNotContain("1234,5", File.ReadAllText(ruta), StringComparison.Ordinal);
            Assert.False(File.Exists(Path.Combine(temporal, "fallos-validacion.csv")));
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void Entorno_NoRepiteSemillaNiRepeticionesYEscapaCaracteresEspeciales()
    {
        string temporal = DirectorioTemporal();
        try
        {
            EscritorResultadosCsv.Escribir(temporal, ExperimentoDeMuestra());
            List<List<string>> filas = Registros(File.ReadAllText(Path.Combine(temporal, "entorno.csv")));

            Assert.Equal(1, filas.Count(fila => fila[0] == "Semilla"));
            Assert.Equal(1, filas.Count(fila => fila[0] == "Repeticiones"));

            List<string> especial = filas.Single(fila => fila[0] == "Nota");
            Assert.Equal("Nota", especial[0]);
            Assert.Equal("dice \"hola\", y\nsigue\raquí", especial[1]);
            Assert.Equal("Automático", especial[2]);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void Fallos_RepresentanElNuloYNoSeConfundenConCero()
    {
        string temporal = DirectorioTemporal();
        try
        {
            EscritorResultadosCsv.Escribir(temporal, ExperimentoConFallo());
            string ruta = Path.Combine(temporal, "fallos-validacion.csv");
            string[] lineas = File.ReadAllLines(ruta);
            List<string> encabezado = Campos(lineas[0]);
            List<string> fila = Campos(lineas[1]);

            Assert.Equal(["CantidadEntregas", "Configuracion", "Momento", "Repeticion", "CantidadCoincide", "Indicador", "ValorSecuencial", "ValorParalelo"], encabezado);
            Assert.Equal("4", fila[0]);
            Assert.Equal("linea \"a\", b", fila[1]);
            Assert.Equal("Calentamiento", fila[2]);
            Assert.Equal("No aplicable", fila[3]);
            Assert.Equal("No", fila[4]);
            Assert.Equal(nameof(ResultadoSimulacion.TiempoMinimoSegundos), fila[5]);
            Assert.Equal("nulo", fila[6]);
            Assert.Equal("0", fila[7]);
            Assert.Equal(2, lineas.Length);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void CampoConSoloRetornoDeCarro_QuedaCitado()
    {
        string temporal = DirectorioTemporal();
        try
        {
            const string valor = "antes\rdespues";
            EscritorResultadosCsv.Escribir(temporal, ExperimentoConNota(valor));
            List<List<string>> filas = Registros(File.ReadAllText(Path.Combine(temporal, "entorno.csv")));
            List<string> nota = filas.Single(fila => fila[0] == "Nota");

            Assert.Equal(valor, nota[1]);
            Assert.DoesNotContain(',', valor);
            Assert.DoesNotContain('"', valor);
            Assert.DoesNotContain('\n', valor);
            Assert.Contains('\r', valor);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void FalloPorCantidadSinDiferenciasDeIndicador_UsaNingunoYNoAplicable()
    {
        string temporal = DirectorioTemporal();
        try
        {
            var fallo = new FalloValidacion(
                8,
                "Paralela, grado máximo 1",
                repeticion: 2,
                "Medición",
                diferencias: [],
                cantidadCoincide: false);
            ResultadoMedicion medicion = ResultadoMedicion.Crear(
                8,
                ConfiguracionMedicion.Secuencial(),
                new EstadisticasMedicion([1]),
                medianaSecuencial: 1,
                validacionAprobada: false,
                diferencias: null);
            var experimento = new ResultadoExperimento(InformacionEntorno.Omitida(2026, 1), 2026, 1, [medicion], [fallo]);

            EscritorResultadosCsv.Escribir(temporal, experimento);
            List<string> fila = Campos(File.ReadAllLines(Path.Combine(temporal, "fallos-validacion.csv"))[1]);

            Assert.Equal("8", fila[0]);
            Assert.Equal("Medición", fila[2]);
            Assert.Equal("2", fila[3]);
            Assert.Equal("No", fila[4]);
            Assert.Equal("Ninguno", fila[5]);
            Assert.Equal("No aplicable", fila[6]);
            Assert.Equal("No aplicable", fila[7]);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void DestinoVacioOQueEsUnArchivo_NoEscribe()
    {
        string temporal = DirectorioTemporal();
        try
        {
            string archivo = Path.Combine(temporal, "no-es-carpeta.txt");
            File.WriteAllText(archivo, "intacto");
            ResultadoExperimento experimento = ExperimentoDeMuestra();

            Assert.Throws<ArgumentException>(() => EscritorResultadosCsv.Escribir("  ", experimento));
            Assert.Throws<IOException>(() => EscritorResultadosCsv.Escribir(archivo, experimento));
            Assert.Equal("intacto", File.ReadAllText(archivo));
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    private static ResultadoExperimento ExperimentoDeMuestra()
    {
        var secuencial = ResultadoMedicion.Crear(
            10,
            ConfiguracionMedicion.Secuencial(),
            new EstadisticasMedicion([1234.5, 1, 4, 2, 3]),
            medianaSecuencial: 3,
            validacionAprobada: true,
            diferencias: null);
        var paralela = ResultadoMedicion.Crear(
            10,
            ConfiguracionMedicion.Paralela(2),
            new EstadisticasMedicion([0, 0, 0, 0, 0]),
            medianaSecuencial: 3,
            validacionAprobada: true,
            diferencias: null);
        var entorno = new InformacionEntorno(new[]
        {
            new DatoEntorno("Semilla", "2026", InformacionEntorno.OrigenAutomatico),
            new DatoEntorno("Repeticiones", "5", InformacionEntorno.OrigenAutomatico),
            new DatoEntorno("Nota", "dice \"hola\", y\nsigue\raquí", InformacionEntorno.OrigenAutomatico)
        });

        return new ResultadoExperimento(entorno, 2026, 5, [secuencial, paralela], []);
    }

    private static ResultadoExperimento ExperimentoConNota(string nota)
    {
        ResultadoMedicion secuencial = ResultadoMedicion.Crear(
            1,
            ConfiguracionMedicion.Secuencial(),
            new EstadisticasMedicion([1]),
            medianaSecuencial: 1,
            validacionAprobada: true,
            diferencias: null);
        var entorno = new InformacionEntorno(
        [
            new DatoEntorno("Nota", nota, InformacionEntorno.OrigenAutomatico)
        ]);

        return new ResultadoExperimento(entorno, 2026, 1, [secuencial], []);
    }

    private static ResultadoExperimento ExperimentoConFallo()
    {
        var fallo = new FalloValidacion(
            4,
            "linea \"a\", b",
            repeticion: null,
            "Calentamiento",
            [new DiferenciaResultado(nameof(ResultadoSimulacion.TiempoMinimoSegundos), null, 0)],
            cantidadCoincide: false);
        ResultadoMedicion medicion = ResultadoMedicion.Crear(
            4,
            ConfiguracionMedicion.Secuencial(),
            new EstadisticasMedicion([1]),
            medianaSecuencial: 1,
            validacionAprobada: false,
            diferencias: fallo.Diferencias);

        return new ResultadoExperimento(InformacionEntorno.Omitida(2026, 1), 2026, 1, [medicion], [fallo]);
    }

    private static List<List<string>> Registros(string texto)
    {
        var registros = new List<List<string>>();
        var actual = new StringBuilder();
        bool entreComillas = false;
        var campos = new List<string>();
        for (int indice = 0; indice < texto.Length; indice++)
        {
            char caracter = texto[indice];
            if (entreComillas)
            {
                if (caracter == '"')
                {
                    if (indice + 1 < texto.Length && texto[indice + 1] == '"')
                    {
                        actual.Append('"');
                        indice++;
                    }
                    else
                    {
                        entreComillas = false;
                    }
                }
                else
                {
                    actual.Append(caracter);
                }

                continue;
            }

            if (caracter == '"')
            {
                entreComillas = true;
            }
            else if (caracter == ',')
            {
                campos.Add(actual.ToString());
                actual.Clear();
            }
            else if (caracter == '\n')
            {
                campos.Add(actual.ToString());
                actual.Clear();
                registros.Add(campos);
                campos = [];
            }
            else if (caracter != '\r')
            {
                actual.Append(caracter);
            }
        }

        if (actual.Length > 0 || campos.Count > 0)
        {
            campos.Add(actual.ToString());
            registros.Add(campos);
        }

        return registros;
    }

    private static List<string> Campos(string linea)
    {
        var campos = new List<string>();
        var actual = new StringBuilder();
        bool entreComillas = false;
        for (int indice = 0; indice < linea.Length; indice++)
        {
            char caracter = linea[indice];
            if (entreComillas)
            {
                if (caracter == '"')
                {
                    if (indice + 1 < linea.Length && linea[indice + 1] == '"')
                    {
                        actual.Append('"');
                        indice++;
                    }
                    else
                    {
                        entreComillas = false;
                    }
                }
                else
                {
                    actual.Append(caracter);
                }
            }
            else if (caracter == '"')
            {
                entreComillas = true;
            }
            else if (caracter == ',')
            {
                campos.Add(actual.ToString());
                actual.Clear();
            }
            else
            {
                actual.Append(caracter);
            }
        }

        campos.Add(actual.ToString());
        return campos;
    }

    private static string DirectorioTemporal()
    {
        string ruta = Path.Combine(Path.GetTempPath(), "simulador-csv-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(ruta);
        return ruta;
    }
}
