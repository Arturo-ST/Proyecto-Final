using SimuladorEntregas.Mediciones;

namespace SimuladorEntregas.Informes;

public static class ParametrosDeConsola
{
    public const int SemillaPredeterminada = MedidorRendimiento.SemillaDeReferencia;

    public const int GradoPredeterminado = -1;

    // Tope de la consola. El simulador no lo aplica.
    public const int LimiteDeEntregas = 1_000_000;

    public static readonly IReadOnlyList<int> TamanosOficiales = [10_000, 100_000, 1_000_000];
}
