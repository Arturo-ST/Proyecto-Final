namespace SimuladorEntregas.Modelos;

/// <summary>
/// Nivel de tráfico de un tramo, según un entero entre 0 y 99.
/// </summary>
public enum NivelTrafico
{
    /// <summary>
    /// Valores de 0 a 59. El tiempo base se mantiene.
    /// </summary>
    Normal,

    /// <summary>
    /// Valores de 60 a 89. El tiempo base aumenta un 50 %.
    /// </summary>
    Moderado,

    /// <summary>
    /// Valores de 90 a 99. El tiempo base se duplica.
    /// </summary>
    Congestionado
}
