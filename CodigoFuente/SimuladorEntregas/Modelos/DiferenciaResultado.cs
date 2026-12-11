namespace SimuladorEntregas.Modelos;

public sealed class DiferenciaResultado
{
    public DiferenciaResultado(string nombreIndicador, object? valorSecuencial, object? valorParalelo)
    {
        if (string.IsNullOrWhiteSpace(nombreIndicador))
        {
            throw new ArgumentException("El indicador debe tener un nombre.", nameof(nombreIndicador));
        }

        NombreIndicador = nombreIndicador;
        ValorSecuencial = valorSecuencial;
        ValorParalelo = valorParalelo;
    }

    public string NombreIndicador { get; }

    // object? para no convertir un nulo en cero ni redondear el double.
    public object? ValorSecuencial { get; }

    public object? ValorParalelo { get; }
}
