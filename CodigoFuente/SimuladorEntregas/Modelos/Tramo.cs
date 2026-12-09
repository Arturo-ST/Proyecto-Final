namespace SimuladorEntregas.Modelos;

/// <summary>
/// Tramo de una entrega. Guarda el tiempo base, en segundos, y el valor de tráfico asignado.
/// </summary>
public sealed class Tramo
{
    public const int SegundosPorMinuto = 60;
    public const int ValorTraficoMinimo = 0;
    public const int ValorTraficoMaximo = 99;
    public const int LimiteSuperiorTraficoNormal = 59;
    public const int LimiteSuperiorTraficoModerado = 89;

    public const int TiempoBaseCentroAAvenidaSegundos = 8 * SegundosPorMinuto;
    public const int TiempoBaseAvenidaAZonaSegundos = 12 * SegundosPorMinuto;
    public const int TiempoBaseZonaADestinoSegundos = 5 * SegundosPorMinuto;

    /// <summary>
    /// Crea un tramo y calcula su duración en segundos enteros.
    /// </summary>
    public Tramo(string nombre, int tiempoBaseSegundos, int valorTrafico)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del tramo es obligatorio.", nameof(nombre));
        }

        if (tiempoBaseSegundos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tiempoBaseSegundos), tiempoBaseSegundos, "El tiempo base no puede ser negativo.");
        }

        Nombre = nombre;
        TiempoBaseSegundos = tiempoBaseSegundos;
        ValorTrafico = valorTrafico;
        Nivel = ClasificarTrafico(valorTrafico);
        TiempoSegundos = CalcularTiempoSegundos(tiempoBaseSegundos, Nivel);
    }

    public string Nombre { get; }

    public int TiempoBaseSegundos { get; }

    public int ValorTrafico { get; }

    public NivelTrafico Nivel { get; }

    public int TiempoSegundos { get; }

    /// <summary>
    /// Clasifica un entero de tráfico: normal hasta 59, moderado hasta 89 y congestionado hasta 99.
    /// </summary>
    public static NivelTrafico ClasificarTrafico(int valorTrafico)
    {
        if (valorTrafico < ValorTraficoMinimo || valorTrafico > ValorTraficoMaximo)
        {
            throw new ArgumentOutOfRangeException(nameof(valorTrafico), valorTrafico, "El valor de tráfico debe ser un entero entre 0 y 99.");
        }

        if (valorTrafico <= LimiteSuperiorTraficoNormal)
        {
            return NivelTrafico.Normal;
        }

        if (valorTrafico <= LimiteSuperiorTraficoModerado)
        {
            return NivelTrafico.Moderado;
        }

        return NivelTrafico.Congestionado;
    }

    /// <summary>
    /// Calcula la duración del tramo en segundos enteros.
    /// El aumento del 50 % se hace con (tiempo * 3) / 2, sin decimales.
    /// </summary>
    public static int CalcularTiempoSegundos(int tiempoBaseSegundos, NivelTrafico nivel)
    {
        if (tiempoBaseSegundos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tiempoBaseSegundos), tiempoBaseSegundos, "El tiempo base no puede ser negativo.");
        }

        return nivel switch
        {
            NivelTrafico.Normal => tiempoBaseSegundos,
            NivelTrafico.Moderado => tiempoBaseSegundos * 3 / 2,
            NivelTrafico.Congestionado => tiempoBaseSegundos * 2,
            _ => throw new ArgumentOutOfRangeException(nameof(nivel), nivel, "Nivel de tráfico no reconocido.")
        };
    }
}
