namespace SimuladorEntregas.Informes;

/// <summary>
/// Carpeta aceptada para escribir, o el motivo por el que se rechazó.
/// </summary>
public sealed class DestinoDeResultados
{
    private DestinoDeResultados(bool aceptado, string carpeta, string mensaje)
    {
        Aceptado = aceptado;
        Carpeta = carpeta;
        Mensaje = mensaje;
    }

    public bool Aceptado { get; }

    public string Carpeta { get; }

    public string Mensaje { get; }

    public static DestinoDeResultados Aceptar(string carpeta)
    {
        return new DestinoDeResultados(true, carpeta, string.Empty);
    }

    public static DestinoDeResultados Rechazar(string mensaje)
    {
        return new DestinoDeResultados(false, string.Empty, mensaje);
    }
}
