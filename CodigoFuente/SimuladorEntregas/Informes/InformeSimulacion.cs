using System.Globalization;
using System.Text;
using SimuladorEntregas.Mediciones;
using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Informe de una simulación: indicadores operativos, validación y tiempos individuales de demostración.
/// </summary>
public static class InformeSimulacion
{
    private const int AnchoDeBarra = 32;

    public static void Escribir(TextWriter salida, PresentacionDeSimulacion presentacion)
    {
        ArgumentNullException.ThrowIfNull(salida);
        ArgumentNullException.ThrowIfNull(presentacion);

        var texto = new StringBuilder();
        texto.AppendLine("Informe operativo de las entregas");
        texto.AppendLine("----------------------------------");
        texto.AppendLine("Cantidad solicitada: " + presentacion.CantidadSolicitada.ToString(CultureInfo.InvariantCulture));
        texto.AppendLine("Semilla: " + presentacion.Semilla.ToString(CultureInfo.InvariantCulture));
        texto.AppendLine("Grado máximo configurado: " + presentacion.GradoMaximoParalelismo.ToString(CultureInfo.InvariantCulture));
        texto.AppendLine("El grado máximo limita el paralelismo. No representa la cantidad efectiva de hilos.");
        texto.AppendLine("Las dos simulaciones recorrieron la misma lista de escenarios.");
        texto.AppendLine();
        texto.AppendLine(Tabla(presentacion.Secuencial, presentacion.Paralela));
        texto.AppendLine();
        texto.AppendLine("El tiempo acumulado es la suma de las duraciones simuladas de las entregas.");
        texto.AppendLine("No es la duración de una jornada real de reparto ni el tiempo computacional de esta ejecución.");
        texto.AppendLine("Los porcentajes se muestran con dos decimales. La validación comparó los valores originales, sin ese formato.");
        texto.AppendLine();
        EscribirValidacion(texto, presentacion);
        texto.AppendLine();
        EscribirRendimiento(texto, presentacion);
        salida.Write(texto.ToString());
    }

    private static string Tabla(ResultadoSimulacion secuencial, ResultadoSimulacion paralela)
    {
        IReadOnlyList<FormateadorResultados.FilaDeIndicador> filasSecuenciales = FormateadorResultados.Indicadores(secuencial);
        IReadOnlyList<FormateadorResultados.FilaDeIndicador> filasParalelas = FormateadorResultados.Indicadores(paralela);
        int anchoNombre = Math.Max("Indicador".Length, filasSecuenciales.Max(fila => fila.Nombre.Length));
        int anchoSecuencial = Math.Max("Secuencial".Length, filasSecuenciales.Max(fila => fila.Texto.Length));
        int anchoParalelo = Math.Max("Paralela".Length, filasParalelas.Max(fila => fila.Texto.Length));

        var texto = new StringBuilder();
        texto.AppendLine(Linea(anchoNombre, anchoSecuencial, anchoParalelo, "Indicador", "Secuencial", "Paralela"));
        texto.AppendLine(new string('-', anchoNombre + anchoSecuencial + anchoParalelo + 6));
        for (int indice = 0; indice < filasSecuenciales.Count; indice++)
        {
            texto.AppendLine(Linea(
                anchoNombre,
                anchoSecuencial,
                anchoParalelo,
                filasSecuenciales[indice].Nombre,
                filasSecuenciales[indice].Texto,
                filasParalelas[indice].Texto));
        }

        return texto.ToString().TrimEnd();
    }

    private static string Linea(int anchoNombre, int anchoSecuencial, int anchoParalelo, string nombre, string secuencial, string paralela)
    {
        return nombre.PadRight(anchoNombre) + " | " + secuencial.PadRight(anchoSecuencial) + " | " + paralela.PadRight(anchoParalelo);
    }

    private static void EscribirValidacion(StringBuilder texto, PresentacionDeSimulacion presentacion)
    {
        ResultadoValidacion validacion = presentacion.Validacion;
        bool aprobada = presentacion.PublicarComparacionDeRendimiento;
        texto.AppendLine("Validación");
        texto.AppendLine("Estado: " + (aprobada ? "Aprobada" : "No aprobada"));
        texto.AppendLine("Indicadores comparados: " + validacion.CantidadIndicadoresComparados.ToString(CultureInfo.InvariantCulture));
        texto.AppendLine("Diferencias: " + validacion.CantidadDiferencias.ToString(CultureInfo.InvariantCulture));
        texto.AppendLine("Cantidad de entregas esperada: " + presentacion.CantidadSolicitada.ToString(CultureInfo.InvariantCulture));
        texto.AppendLine("La cantidad secuencial coincide con la esperada: " + (presentacion.Secuencial.CantidadEntregas == presentacion.CantidadSolicitada ? "sí" : "no"));
        texto.AppendLine("La cantidad paralela coincide con la esperada: " + (presentacion.Paralela.CantidadEntregas == presentacion.CantidadSolicitada ? "sí" : "no"));

        if (aprobada)
        {
            texto.AppendLine("Los resultados coinciden. Validación aprobada.");
            return;
        }

        if (validacion.Coinciden)
        {
            texto.AppendLine("Los nueve indicadores coinciden, pero la cantidad no es la solicitada.");
            return;
        }

        texto.AppendLine("Diferencias encontradas:");
        foreach (DiferenciaResultado diferencia in validacion.Diferencias)
        {
            texto.AppendLine("Indicador: " + diferencia.NombreIndicador + " (" + FormateadorResultados.NombreComprensible(diferencia.NombreIndicador) + ")");
            texto.AppendLine("Valor secuencial: " + FormateadorResultados.FormatearValorOriginal(diferencia.ValorSecuencial));
            texto.AppendLine("Valor paralelo: " + FormateadorResultados.FormatearValorOriginal(diferencia.ValorParalelo));
        }
    }

    private static void EscribirRendimiento(StringBuilder texto, PresentacionDeSimulacion presentacion)
    {
        texto.AppendLine("Rendimiento computacional de esta demostración");
        texto.AppendLine("Medición individual de demostración. No es la mediana del experimento oficial de cinco repeticiones.");
        texto.AppendLine("Tiempo computacional secuencial: " + FormateadorResultados.FormatearMilisegundos(presentacion.MilisegundosSecuenciales));
        texto.AppendLine("Tiempo computacional paralelo: " + FormateadorResultados.FormatearMilisegundos(presentacion.MilisegundosParalelos));
        texto.AppendLine("Grado máximo configurado: " + presentacion.GradoMaximoParalelismo.ToString(CultureInfo.InvariantCulture));

        if (!presentacion.PublicarComparacionDeRendimiento)
        {
            texto.AppendLine(presentacion.Validacion.Coinciden
                ? "La cantidad procesada no es la solicitada. Speedup, eficiencia nominal, reducción porcentual y diferencia absoluta no se publican."
                : "La validación no fue aprobada. Speedup, eficiencia nominal, reducción porcentual y diferencia absoluta no se publican.");
            return;
        }

        double? speedup = ResultadoMedicion.CalcularSpeedup(presentacion.MilisegundosSecuenciales, presentacion.MilisegundosParalelos);
        double? eficiencia = ResultadoMedicion.CalcularEficienciaNominal(speedup, presentacion.GradoMaximoParalelismo);
        double? reduccion = ResultadoMedicion.CalcularReduccionPorcentual(presentacion.MilisegundosSecuenciales, presentacion.MilisegundosParalelos);
        double diferencia = Math.Abs(presentacion.MilisegundosSecuenciales - presentacion.MilisegundosParalelos);

        texto.AppendLine("Speedup: " + FormateadorResultados.FormatearOpcional(speedup));
        texto.AppendLine("Eficiencia nominal: " + (eficiencia is null ? "No aplicable" : FormateadorResultados.FormatearCantidad(eficiencia.Value) + " %"));
        texto.AppendLine("Reducción porcentual: " + (reduccion is null ? "No aplicable" : FormateadorResultados.FormatearCantidad(reduccion.Value) + " %"));
        texto.AppendLine("Diferencia absoluta: " + FormateadorResultados.FormatearMilisegundos(diferencia));
        texto.AppendLine("Las barras comparan los dos tiempos de esta ejecución. La más larga es el mayor tiempo.");
        double maximo = Math.Max(presentacion.MilisegundosSecuenciales, presentacion.MilisegundosParalelos);
        texto.AppendLine(FormateadorResultados.CrearBarra("Secuencial", presentacion.MilisegundosSecuenciales, maximo, AnchoDeBarra));
        texto.AppendLine(FormateadorResultados.CrearBarra("Paralela  ", presentacion.MilisegundosParalelos, maximo, AnchoDeBarra));
    }
}
