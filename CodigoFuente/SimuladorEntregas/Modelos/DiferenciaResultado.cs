namespace SimuladorEntregas.Modelos;

/// <summary>
/// Discrepancia entre un indicador de la simulación secuencial y el mismo indicador de la paralela.
/// Los valores originales se guardan en object? para conservar un nulo distinto de cero y no redondear un double.
/// El validador solo coloca ahí números y nulos.
/// </summary>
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

    public object? ValorSecuencial { get; }

    public object? ValorParalelo { get; }
}
