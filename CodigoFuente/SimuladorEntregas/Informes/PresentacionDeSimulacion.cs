using SimuladorEntregas.Modelos;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Datos de una demostración: la misma lista, los dos resultados, la validación y dos tiempos individuales.
/// </summary>
public sealed class PresentacionDeSimulacion
{
    public PresentacionDeSimulacion(
        int cantidadSolicitada,
        int semilla,
        int gradoMaximoParalelismo,
        ResultadoSimulacion secuencial,
        ResultadoSimulacion paralela,
        ResultadoValidacion validacion,
        double milisegundosSecuenciales,
        double milisegundosParalelos)
    {
        ArgumentNullException.ThrowIfNull(secuencial);
        ArgumentNullException.ThrowIfNull(paralela);
        ArgumentNullException.ThrowIfNull(validacion);

        if (cantidadSolicitada < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadSolicitada), cantidadSolicitada, "La cantidad solicitada debe ser positiva.");
        }

        if (gradoMaximoParalelismo == 0 || gradoMaximoParalelismo < -1)
        {
            throw new ArgumentOutOfRangeException(nameof(gradoMaximoParalelismo), gradoMaximoParalelismo, "El grado máximo debe ser -1 o un entero positivo.");
        }

        ValidarTiempo(milisegundosSecuenciales, nameof(milisegundosSecuenciales));
        ValidarTiempo(milisegundosParalelos, nameof(milisegundosParalelos));

        CantidadSolicitada = cantidadSolicitada;
        Semilla = semilla;
        GradoMaximoParalelismo = gradoMaximoParalelismo;
        Secuencial = secuencial;
        Paralela = paralela;
        Validacion = validacion;
        MilisegundosSecuenciales = milisegundosSecuenciales;
        MilisegundosParalelos = milisegundosParalelos;
    }

    public int CantidadSolicitada { get; }

    public int Semilla { get; }

    public int GradoMaximoParalelismo { get; }

    public ResultadoSimulacion Secuencial { get; }

    public ResultadoSimulacion Paralela { get; }

    public ResultadoValidacion Validacion { get; }

    public double MilisegundosSecuenciales { get; }

    public double MilisegundosParalelos { get; }

    public bool CantidadEsperadaCoincide =>
        Secuencial.CantidadEntregas == CantidadSolicitada
        && Paralela.CantidadEntregas == CantidadSolicitada;

    /// <summary>
    /// Los indicadores comparativos solo se publican cuando los nueve indicadores coinciden y la cantidad es la pedida.
    /// </summary>
    public bool PublicarComparacionDeRendimiento => Validacion.Coinciden && CantidadEsperadaCoincide;

    private static void ValidarTiempo(double milisegundos, string nombre)
    {
        if (double.IsNaN(milisegundos) || double.IsInfinity(milisegundos) || milisegundos < 0)
        {
            throw new ArgumentOutOfRangeException(nombre, milisegundos, "El tiempo computacional debe ser finito y no negativo.");
        }
    }
}
