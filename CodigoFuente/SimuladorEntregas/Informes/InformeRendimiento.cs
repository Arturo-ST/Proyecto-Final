using System.Globalization;
using System.Text;
using SimuladorEntregas.Mediciones;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Resumen del experimento de cinco repeticiones y del entorno en el que se midió.
/// </summary>
public static class InformeRendimiento
{
    private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;

    public static void Escribir(TextWriter salida, ResultadoExperimento experimento)
    {
        ArgumentNullException.ThrowIfNull(salida);
        ArgumentNullException.ThrowIfNull(experimento);

        var texto = new StringBuilder();
        texto.AppendLine("Experimento de rendimiento");
        texto.AppendLine("--------------------------");
        texto.AppendLine("Semilla: " + experimento.Semilla.ToString(Cultura));
        texto.AppendLine("Repeticiones: " + experimento.Repeticiones.ToString(Cultura));
        texto.AppendLine(ResultadoExperimento.DescripcionDelOrden);
        texto.AppendLine("La comparación usa la mediana. Estas filas no son mediciones individuales de una sola pasada.");
        texto.AppendLine("Validación del experimento: " + (experimento.ValidacionAprobada ? "Aprobada" : "No aprobada"));
        texto.AppendLine();

        foreach (int cantidad in experimento.Mediciones.Select(medicion => medicion.CantidadEntregas).Distinct())
        {
            var delTamano = new List<ResultadoMedicion>();
            foreach (ResultadoMedicion medicion in experimento.Mediciones)
            {
                if (medicion.CantidadEntregas == cantidad)
                {
                    delTamano.Add(medicion);
                }
            }

            texto.AppendLine("Tamaño: " + cantidad.ToString(Cultura) + " entregas");
            texto.AppendLine(Tabla(delTamano));
            texto.AppendLine(DescribirMejorConfiguracion(delTamano));
            texto.AppendLine();
        }

        texto.AppendLine("Entorno experimental");
        foreach (DatoEntorno dato in experimento.Entorno.Datos)
        {
            texto.AppendLine(dato.Nombre + ": " + dato.Valor + " (" + dato.Origen + ")");
        }

        salida.Write(texto.ToString());
    }

    public static string DescribirMejorConfiguracion(IReadOnlyList<ResultadoMedicion> delTamano)
    {
        ArgumentNullException.ThrowIfNull(delTamano);

        var paralelas = new List<ResultadoMedicion>();
        ResultadoMedicion? secuencial = null;
        foreach (ResultadoMedicion medicion in delTamano)
        {
            if (medicion.Configuracion.EsSecuencial)
            {
                secuencial = medicion;
            }
            else if (medicion.ValidacionAprobada)
            {
                paralelas.Add(medicion);
            }
        }

        if (paralelas.Count == 0)
        {
            return "No hay una configuración paralela con validación aprobada, así que no se identifica una mediana mínima.";
        }

        double menor = paralelas.Min(medicion => medicion.Estadisticas.Mediana);
        var mejores = new List<ResultadoMedicion>();
        foreach (ResultadoMedicion medicion in paralelas)
        {
            if (medicion.Estadisticas.Mediana == menor)
            {
                mejores.Add(medicion);
            }
        }

        string nombres = string.Join("; ", mejores.Select(medicion => medicion.Configuracion.Nombre));
        string mediana = FormateadorResultados.FormatearMilisegundos(menor);
        if (secuencial is not null && secuencial.ValidacionAprobada && secuencial.Estadisticas.Mediana < menor)
        {
            return "La versión secuencial fue más rápida que todas las configuraciones paralelas. Su mediana es "
                + FormateadorResultados.FormatearMilisegundos(secuencial.Estadisticas.Mediana)
                + ". La menor mediana paralela observada es " + mediana + ", de: " + nombres + ".";
        }

        return "La menor mediana paralela observada en este tamaño es " + mediana + ", de: " + nombres + ".";
    }

    private static string Tabla(IReadOnlyList<ResultadoMedicion> mediciones)
    {
        var texto = new StringBuilder();
        texto.AppendLine("Configuración | Mediana | Promedio | Mínimo | Máximo | Speedup | Eficiencia nominal | Reducción porcentual | Validación");
        foreach (ResultadoMedicion medicion in mediciones)
        {
            texto.AppendLine(string.Join(" | ",
                medicion.Configuracion.Nombre,
                FormateadorResultados.FormatearMilisegundos(medicion.Estadisticas.Mediana),
                FormateadorResultados.FormatearMilisegundos(medicion.Estadisticas.Promedio),
                FormateadorResultados.FormatearMilisegundos(medicion.Estadisticas.Minimo),
                FormateadorResultados.FormatearMilisegundos(medicion.Estadisticas.Maximo),
                TextoSpeedup(medicion),
                TextoEficiencia(medicion),
                TextoReduccion(medicion),
                medicion.ValidacionAprobada ? "Aprobada" : "No aprobada"));
        }

        return texto.ToString().TrimEnd();
    }

    private static string TextoSpeedup(ResultadoMedicion medicion)
    {
        if (medicion.Configuracion.EsSecuencial)
        {
            return "Referencia";
        }

        if (!medicion.ValidacionAprobada)
        {
            return "No publicado";
        }

        return FormateadorResultados.FormatearOpcional(medicion.Speedup);
    }

    private static string TextoEficiencia(ResultadoMedicion medicion)
    {
        if (!medicion.ValidacionAprobada)
        {
            return medicion.Configuracion.EsSecuencial ? "No aplicable" : "No publicado";
        }

        return medicion.EficienciaNominal is double valor
            ? FormateadorResultados.FormatearCantidad(valor) + " %"
            : "No aplicable";
    }

    private static string TextoReduccion(ResultadoMedicion medicion)
    {
        if (medicion.Configuracion.EsSecuencial)
        {
            return "Referencia";
        }

        if (!medicion.ValidacionAprobada)
        {
            return "No publicado";
        }

        return medicion.ReduccionPorcentual is double valor
            ? FormateadorResultados.FormatearCantidad(valor) + " %"
            : "No aplicable";
    }
}
