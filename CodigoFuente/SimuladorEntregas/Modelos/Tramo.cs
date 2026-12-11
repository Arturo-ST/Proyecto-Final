namespace SimuladorEntregas.Modelos;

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

    public static int CalcularTiempoSegundos(int tiempoBaseSegundos, NivelTrafico nivel)
    {
        if (tiempoBaseSegundos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tiempoBaseSegundos), tiempoBaseSegundos, "El tiempo base no puede ser negativo.");
        }

        return nivel switch
        {
            NivelTrafico.Normal => tiempoBaseSegundos,
            NivelTrafico.Moderado => tiempoBaseSegundos * 3 / 2, // 50 % en enteros, sin decimales.
            NivelTrafico.Congestionado => tiempoBaseSegundos * 2,
            _ => throw new ArgumentOutOfRangeException(nameof(nivel), nivel, "Nivel de tráfico no reconocido.")
        };
    }
}
