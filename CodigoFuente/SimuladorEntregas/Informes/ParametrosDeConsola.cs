using SimuladorEntregas.Mediciones;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Valores de la interfaz. El límite de entregas protege la consola; el simulador no lo impone.
/// </summary>
public static class ParametrosDeConsola
{
    public const int SemillaPredeterminada = MedidorRendimiento.SemillaDeReferencia;

    public const int GradoPredeterminado = -1;

    public const int LimiteDeEntregas = 1_000_000;

    public static readonly IReadOnlyList<int> TamanosOficiales = [10_000, 100_000, 1_000_000];
}
