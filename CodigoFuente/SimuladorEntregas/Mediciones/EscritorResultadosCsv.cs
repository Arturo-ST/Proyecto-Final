using System.Globalization;
using System.Text;

namespace SimuladorEntregas.Mediciones;

/// <summary>
/// Guarda el experimento en CSV con punto decimal, independiente de la configuración regional.
/// </summary>
public static class EscritorResultadosCsv
{
    private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;
    private static readonly Encoding Codificacion = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);

    public static string Escribir(string carpeta, ResultadoExperimento experimento)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(carpeta);
        ArgumentNullException.ThrowIfNull(experimento);
        Directory.CreateDirectory(carpeta);

        string rutaMediciones = Path.Combine(carpeta, "mediciones.csv");
        string rutaEntorno = Path.Combine(carpeta, "entorno.csv");
        File.WriteAllText(rutaMediciones, TextoMediciones(experimento), Codificacion);
        File.WriteAllText(rutaEntorno, TextoEntorno(experimento), Codificacion);

        if (experimento.Fallos.Count > 0)
        {
            File.WriteAllText(Path.Combine(carpeta, "fallos-validacion.csv"), TextoFallos(experimento), Codificacion);
        }

        return rutaMediciones;
    }

    private static string TextoMediciones(ResultadoExperimento experimento)
    {
        var texto = new StringBuilder();
        var encabezado = new List<string> { "CantidadEntregas", "Configuracion", "GradoMaximoParalelismo" };
        for (int indice = 1; indice <= experimento.Repeticiones; indice++)
        {
            encabezado.Add("Medicion" + indice.ToString(Cultura) + "Ms");
        }

        encabezado.Add("MedianaMs");
        encabezado.Add("PromedioMs");
        encabezado.Add("MinimoMs");
        encabezado.Add("MaximoMs");
        encabezado.Add("Speedup");
        encabezado.Add("EficienciaNominal");
        encabezado.Add("ReduccionPorcentual");
        encabezado.Add("Validacion");
        texto.AppendLine(string.Join(",", encabezado));

        foreach (ResultadoMedicion medicion in experimento.Mediciones)
        {
            var campos = new List<string>
            {
                medicion.CantidadEntregas.ToString(Cultura),
                Campo(medicion.Configuracion.Nombre),
                medicion.Configuracion.GradoMaximoParalelismo?.ToString(Cultura) ?? "No aplicable"
            };

            for (int indice = 0; indice < experimento.Repeticiones; indice++)
            {
                campos.Add(indice < medicion.Estadisticas.Cantidad
                    ? Numero(medicion.Estadisticas.Mediciones[indice])
                    : "No aplicable");
            }

            campos.Add(Numero(medicion.Estadisticas.Mediana));
            campos.Add(Numero(medicion.Estadisticas.Promedio));
            campos.Add(Numero(medicion.Estadisticas.Minimo));
            campos.Add(Numero(medicion.Estadisticas.Maximo));
            campos.Add(medicion.Configuracion.EsSecuencial ? "Referencia" : Opcional(medicion.Speedup));
            campos.Add(Opcional(medicion.EficienciaNominal));
            campos.Add(medicion.Configuracion.EsSecuencial ? "Referencia" : Opcional(medicion.ReduccionPorcentual));
            campos.Add(medicion.ValidacionAprobada ? "Aprobada" : "Inválida");
            texto.AppendLine(string.Join(",", campos));
        }

        return texto.ToString();
    }

    private static string TextoEntorno(ResultadoExperimento experimento)
    {
        var texto = new StringBuilder();
        texto.AppendLine("Nombre,Valor,Origen");
        texto.AppendLine(string.Join(",", Campo("Semilla"), Campo(experimento.Semilla.ToString(Cultura)), Campo(InformacionEntorno.OrigenAutomatico)));
        texto.AppendLine(string.Join(",", Campo("Repeticiones"), Campo(experimento.Repeticiones.ToString(Cultura)), Campo(InformacionEntorno.OrigenAutomatico)));
        texto.AppendLine(string.Join(",", Campo("Orden experimental"), Campo(ResultadoExperimento.DescripcionDelOrden), Campo(InformacionEntorno.OrigenAutomatico)));
        texto.AppendLine(string.Join(",", Campo("Validación del experimento"), Campo(experimento.ValidacionAprobada ? "Aprobada" : "Inválida"), Campo(InformacionEntorno.OrigenAutomatico)));

        foreach (DatoEntorno dato in experimento.Entorno.Datos)
        {
            texto.AppendLine(string.Join(",", Campo(dato.Nombre), Campo(dato.Valor), Campo(dato.Origen)));
        }

        return texto.ToString();
    }

    private static string TextoFallos(ResultadoExperimento experimento)
    {
        var texto = new StringBuilder();
        texto.AppendLine("CantidadEntregas,Configuracion,Momento,Repeticion,CantidadCoincide,Indicador,ValorSecuencial,ValorParalelo");

        foreach (FalloValidacion fallo in experimento.Fallos)
        {
            string repeticion = fallo.Repeticion?.ToString(Cultura) ?? "No aplicable";
            if (fallo.Diferencias.Count == 0)
            {
                texto.AppendLine(string.Join(",",
                    fallo.CantidadEntregas.ToString(Cultura),
                    Campo(fallo.Configuracion),
                    Campo(fallo.Momento),
                    Campo(repeticion),
                    Campo(fallo.CantidadCoincide ? "Sí" : "No"),
                    Campo("Ninguno"),
                    Campo("No aplicable"),
                    Campo("No aplicable")));
                continue;
            }

            foreach (var diferencia in fallo.Diferencias)
            {
                texto.AppendLine(string.Join(",",
                    fallo.CantidadEntregas.ToString(Cultura),
                    Campo(fallo.Configuracion),
                    Campo(fallo.Momento),
                    Campo(repeticion),
                    Campo(fallo.CantidadCoincide ? "Sí" : "No"),
                    Campo(diferencia.NombreIndicador),
                    Campo(Convert.ToString(diferencia.ValorSecuencial, Cultura) ?? "nulo"),
                    Campo(Convert.ToString(diferencia.ValorParalelo, Cultura) ?? "nulo")));
            }
        }

        return texto.ToString();
    }

    private static string Opcional(double? valor)
    {
        return valor is null ? "No aplicable" : Numero(valor.Value);
    }

    private static string Numero(double valor)
    {
        return valor.ToString("G17", Cultura);
    }

    private static string Campo(string valor)
    {
        if (valor.Contains('"', StringComparison.Ordinal) || valor.Contains(',', StringComparison.Ordinal) || valor.Contains('\n', StringComparison.Ordinal))
        {
            return "\"" + valor.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
        }

        return valor;
    }
}
