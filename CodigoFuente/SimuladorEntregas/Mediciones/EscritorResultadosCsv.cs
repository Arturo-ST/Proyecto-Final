using System.Globalization;
using System.Text;

namespace SimuladorEntregas.Mediciones;

/// <summary>
/// Guarda el experimento en CSV con punto decimal, independiente de la configuración regional.
/// Cada archivo se abre con FileMode.CreateNew. Si ya existe, no se reemplaza.
/// Si la escritura del contenido falla después de abrir el archivo, ese archivo puede quedar incompleto: no se borra ni se sustituye.
/// Semilla y repeticiones se escriben una vez: el entorno también las trae y no se repiten.
/// Un campo con coma, comilla, salto de línea o retorno de carro se encierra entre comillas.
/// </summary>
public static class EscritorResultadosCsv
{
    private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;
    private static readonly Encoding Codificacion = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);

    public static string Escribir(string carpeta, ResultadoExperimento experimento)
    {
        return Escribir(carpeta, experimento, null);
    }

    /// <param name="escribirContenido">
    /// Sustituye la escritura del contenido. Las pruebas lo usan para simular un fallo sin cambiar permisos del sistema.
    /// </param>
    public static string Escribir(string carpeta, ResultadoExperimento experimento, Action<Stream, string>? escribirContenido)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(carpeta);
        ArgumentNullException.ThrowIfNull(experimento);

        string carpetaCompleta = Path.GetFullPath(carpeta);
        string rutaMediciones = Path.Combine(carpetaCompleta, "mediciones.csv");
        string rutaEntorno = Path.Combine(carpetaCompleta, "entorno.csv");
        string? rutaFallos = experimento.Fallos.Count > 0
            ? Path.Combine(carpetaCompleta, "fallos-validacion.csv")
            : null;

        ExigirQueNoExista(rutaMediciones);
        ExigirQueNoExista(rutaEntorno);
        if (rutaFallos is not null)
        {
            ExigirQueNoExista(rutaFallos);
        }

        Directory.CreateDirectory(carpetaCompleta);
        CrearExclusivo(rutaMediciones, TextoMediciones(experimento), escribirContenido);
        CrearExclusivo(rutaEntorno, TextoEntorno(experimento), escribirContenido);
        if (rutaFallos is not null)
        {
            CrearExclusivo(rutaFallos, TextoFallos(experimento), escribirContenido);
        }

        return rutaMediciones;
    }

    private static void ExigirQueNoExista(string ruta)
    {
        if (File.Exists(ruta))
        {
            throw new IOException("El archivo ya existe y no se reemplaza: " + ruta);
        }
    }

    /// <summary>
    /// La apertura exclusiva y la escritura del contenido van separadas.
    /// Solo una IOException de FileMode.CreateNew, cuando el archivo ya está en disco, se informa como colisión.
    /// Un fallo posterior, de escritura o de permisos, conserva su excepción original.
    /// </summary>
    private static void CrearExclusivo(string ruta, string contenido, Action<Stream, string>? escribirContenido)
    {
        using FileStream flujo = AbrirExclusivo(ruta);
        if (escribirContenido is null)
        {
            using var escritor = new StreamWriter(flujo, Codificacion);
            escritor.Write(contenido);
            return;
        }

        escribirContenido(flujo, contenido);
    }

    private static FileStream AbrirExclusivo(string ruta)
    {
        try
        {
            return new FileStream(ruta, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        }
        catch (IOException excepcion) when (File.Exists(ruta))
        {
            throw new IOException("El archivo ya existe y no se reemplaza: " + ruta, excepcion);
        }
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
            if (dato.Nombre is "Semilla" or "Repeticiones")
            {
                continue;
            }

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
                    Campo(TextoValor(diferencia.ValorSecuencial)),
                    Campo(TextoValor(diferencia.ValorParalelo))));
            }
        }

        return texto.ToString();
    }

    private static string TextoValor(object? valor)
    {
        if (valor is null)
        {
            return "nulo";
        }

        return Convert.ToString(valor, Cultura) ?? "nulo";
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
        if (valor.Contains('"', StringComparison.Ordinal)
            || valor.Contains(',', StringComparison.Ordinal)
            || valor.Contains('\n', StringComparison.Ordinal)
            || valor.Contains('\r', StringComparison.Ordinal))
        {
            return "\"" + valor.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
        }

        return valor;
    }
}
