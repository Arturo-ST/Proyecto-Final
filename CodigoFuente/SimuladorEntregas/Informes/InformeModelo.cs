using System.Text;
using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Explicación del modelo implementado. Los números salen de las constantes del código.
/// </summary>
public static class InformeModelo
{
    public static void Escribir(TextWriter salida)
    {
        ArgumentNullException.ThrowIfNull(salida);
        salida.Write(Texto());
    }

    public static string Texto()
    {
        int minutosCentro = Tramo.TiempoBaseCentroAAvenidaSegundos / Tramo.SegundosPorMinuto;
        int minutosAvenida = Tramo.TiempoBaseAvenidaAZonaSegundos / Tramo.SegundosPorMinuto;
        int minutosZona = Tramo.TiempoBaseZonaADestinoSegundos / Tramo.SegundosPorMinuto;
        int valores = Tramo.ValorTraficoMaximo - Tramo.ValorTraficoMinimo + 1;
        int normales = Tramo.LimiteSuperiorTraficoNormal - Tramo.ValorTraficoMinimo + 1;
        int moderados = Tramo.LimiteSuperiorTraficoModerado - Tramo.LimiteSuperiorTraficoNormal;
        int congestionados = Tramo.ValorTraficoMaximo - Tramo.LimiteSuperiorTraficoModerado;
        int minutosRapida = ResultadoSimulacion.LimiteEntregaRapidaSegundos / Tramo.SegundosPorMinuto;
        int minutosDemorada = ResultadoSimulacion.LimiteEntregaDemoradaSegundos / Tramo.SegundosPorMinuto;

        var texto = new StringBuilder();
        texto.AppendLine("Información del modelo");
        texto.AppendLine("----------------------");
        texto.AppendLine("Tiempos base");
        texto.AppendLine("Tramo 1, del centro a la avenida: " + minutosCentro + " minutos.");
        texto.AppendLine("Tramo 2, de la avenida a la zona: " + minutosAvenida + " minutos.");
        texto.AppendLine("Tramo 3, de la zona al destino: " + minutosZona + " minutos.");
        texto.AppendLine();
        texto.AppendLine("Condiciones de tráfico");
        texto.AppendLine("Normal, valores " + Tramo.ValorTraficoMinimo + " a " + Tramo.LimiteSuperiorTraficoNormal
            + ": " + Porcentaje(normales, valores) + ", multiplicador 1. El tiempo base se mantiene.");
        texto.AppendLine("Moderado, valores " + (Tramo.LimiteSuperiorTraficoNormal + 1) + " a " + Tramo.LimiteSuperiorTraficoModerado
            + ": " + Porcentaje(moderados, valores) + ", multiplicador 1.5. El aumento del 50 % usa segundos enteros, (tiempo * 3) / 2.");
        texto.AppendLine("Congestionado, valores " + (Tramo.LimiteSuperiorTraficoModerado + 1) + " a " + Tramo.ValorTraficoMaximo
            + ": " + Porcentaje(congestionados, valores) + ", multiplicador 2. El tiempo base se duplica.");
        texto.AppendLine();
        texto.AppendLine("Modelo matemático");
        texto.AppendLine("Tiempo total de entrega = suma de los tiempos ajustados de los tres tramos.");
        texto.AppendLine();
        texto.AppendLine("Clasificación");
        texto.AppendLine("Entrega rápida: hasta " + minutosRapida + " minutos inclusive ("
            + ResultadoSimulacion.LimiteEntregaRapidaSegundos + " segundos).");
        texto.AppendLine("Entrega demorada: superior a " + minutosDemorada + " minutos ("
            + ResultadoSimulacion.LimiteEntregaDemoradaSegundos + " segundos). Un tiempo de exactamente "
            + minutosDemorada + " minutos no es demorado.");
        texto.AppendLine();
        texto.AppendLine("Implementaciones");
        texto.AppendLine("Secuencial: recorrido mediante foreach.");
        texto.AppendLine("Paralela: Parallel.For, acumuladores locales y reducción sincronizada mediante lock.");
        texto.AppendLine();
        texto.AppendLine("La descomposición es por entrega completa, no por tramo.");
        texto.AppendLine("Cada entrega se calcula con sus propios datos y no depende del resultado de otra.");
        texto.AppendLine("Cada trabajador acumula en su propio objeto. El acumulador compartido solo se actualiza dentro del lock, al combinar una partición.");
        texto.AppendLine("La reducción suma conteos y segundos, y conserva el mínimo y el máximo. No promedia promedios parciales.");
        texto.AppendLine("La duración simulada es el tiempo de reparto de las entregas. El tiempo computacional es lo que tarda el programa en ejecutar el algoritmo.");
        return texto.ToString();
    }

    private static string Porcentaje(int parte, int total)
    {
        return (parte * 100 / total).ToString(System.Globalization.CultureInfo.InvariantCulture) + "%";
    }
}
