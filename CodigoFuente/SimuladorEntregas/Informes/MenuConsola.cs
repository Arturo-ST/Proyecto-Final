using System.Globalization;
using SimuladorEntregas.Mediciones;

namespace SimuladorEntregas.Informes;

/// <summary>
/// Menú de la aplicación. Lee por TextReader y escribe por TextWriter, sin Clear ni ReadKey.
/// </summary>
public sealed class MenuConsola
{
    private readonly TextReader _entrada;
    private readonly TextWriter _salida;
    private readonly EjecutorDeSimulacion _ejecutor;
    private readonly Func<ResultadoExperimento> _medir;
    private readonly string _directorioDeTrabajo;

    public MenuConsola(
        TextReader entrada,
        TextWriter salida,
        EjecutorDeSimulacion? ejecutor = null,
        Func<ResultadoExperimento>? medirExperimento = null,
        string? directorioDeTrabajo = null)
    {
        ArgumentNullException.ThrowIfNull(entrada);
        ArgumentNullException.ThrowIfNull(salida);
        _entrada = entrada;
        _salida = salida;
        _ejecutor = ejecutor ?? new EjecutorDeSimulacion();
        _medir = medirExperimento ?? (() => new MedidorRendimiento().Medir(ParametrosDeConsola.TamanosOficiales));
        _directorioDeTrabajo = directorioDeTrabajo ?? Directory.GetCurrentDirectory();
    }

    public static IReadOnlyList<ConfiguracionMedicion> OpcionesDeGrado(int procesadoresLogicos)
    {
        var opciones = new List<ConfiguracionMedicion>();
        foreach (ConfiguracionMedicion configuracion in ConfiguracionMedicion.CrearPlan(procesadoresLogicos))
        {
            if (!configuracion.EsSecuencial)
            {
                opciones.Add(configuracion);
            }
        }

        return opciones;
    }

    public void Ejecutar()
    {
        bool seguir = true;
        while (seguir)
        {
            EscribirMenu();
            string? opcion = _entrada.ReadLine();
            if (opcion is null)
            {
                InformarFinDeEntrada();
                return;
            }

            switch (opcion.Trim())
            {
                case "1":
                    seguir = EjecutarSimulacion(ParametrosDeConsola.TamanosOficiales[0]);
                    break;
                case "2":
                    seguir = EjecutarSimulacion(ParametrosDeConsola.TamanosOficiales[1]);
                    break;
                case "3":
                    seguir = EjecutarSimulacion(ParametrosDeConsola.TamanosOficiales[2]);
                    break;
                case "4":
                    seguir = EjecutarSimulacion(cantidadFija: null);
                    break;
                case "5":
                    seguir = EjecutarExperimento();
                    break;
                case "6":
                    InformeModelo.Escribir(_salida);
                    break;
                case "0":
                    _salida.WriteLine("Hasta luego.");
                    return;
                default:
                    _salida.WriteLine("Opción no reconocida. Escriba un número del menú.");
                    break;
            }
        }
    }

    private void EscribirMenu()
    {
        _salida.WriteLine("Simulador de tiempos de entrega");
        _salida.WriteLine("================================");
        _salida.WriteLine("1. Ejecutar simulación de 10,000 entregas.");
        _salida.WriteLine("2. Ejecutar simulación de 100,000 entregas.");
        _salida.WriteLine("3. Ejecutar simulación de 1,000,000 de entregas.");
        _salida.WriteLine("4. Ejecutar simulación personalizada.");
        _salida.WriteLine("5. Ejecutar experimento de rendimiento.");
        _salida.WriteLine("6. Consultar información del modelo.");
        _salida.WriteLine("0. Salir.");
        _salida.WriteLine("Seleccione una opción:");
    }

    private bool EjecutarSimulacion(int? cantidadFija)
    {
        int cantidad;
        if (cantidadFija is int fija)
        {
            cantidad = fija;
            _salida.WriteLine("Simulación de " + cantidad.ToString(CultureInfo.InvariantCulture) + " entregas.");
        }
        else if (!TryLeerCantidad(out cantidad))
        {
            InformarFinDeEntrada();
            return false;
        }

        if (!TryLeerSemilla(out int semilla) || !TryLeerGrado(out int grado))
        {
            InformarFinDeEntrada();
            return false;
        }

        _salida.WriteLine("Generando una sola lista de escenarios. La validación y este informe quedan fuera del cronómetro.");
        PresentacionDeSimulacion presentacion = _ejecutor.Ejecutar(cantidad, semilla, grado);
        InformeSimulacion.Escribir(_salida, presentacion);
        return true;
    }

    private bool EjecutarExperimento()
    {
        _salida.WriteLine("El experimento mide 10000, 100000 y 1000000 entregas.");
        _salida.WriteLine("Usa cinco repeticiones, calentamiento, validación y rotación del orden.");
        _salida.WriteLine("Los CSV se guardan en una carpeta nueva. Los resultados históricos de Documentacion/Resultados no se modifican.");
        string? confirmacion = LeerLinea("Escriba S para iniciar el experimento, u otra línea para volver al menú:");
        if (confirmacion is null)
        {
            InformarFinDeEntrada();
            return false;
        }

        if (!string.Equals(confirmacion.Trim(), "S", StringComparison.OrdinalIgnoreCase))
        {
            _salida.WriteLine("Experimento cancelado. Se vuelve al menú.");
            return true;
        }

        _salida.WriteLine("Ejecutando el experimento. Puede tardar varios minutos.");
        ResultadoExperimento experimento = _medir();
        DestinoDeResultados destino = ProtectorDeResultados.Resolver(null, _directorioDeTrabajo, DateTimeOffset.Now);
        if (!destino.Aceptado)
        {
            _salida.WriteLine(destino.Mensaje);
            return true;
        }

        if (!AplicacionDeMedicion.Guardar(destino.Carpeta, experimento, _directorioDeTrabajo, _salida, out string? ruta))
        {
            return true;
        }

        InformeRendimiento.Escribir(_salida, experimento);
        _salida.WriteLine("Resultados guardados en:");
        _salida.WriteLine(ruta);
        return true;
    }

    private bool TryLeerCantidad(out int cantidad)
    {
        while (true)
        {
            string? linea = LeerLinea(
                "Cantidad de entregas, entre 1 y " + ParametrosDeConsola.LimiteDeEntregas.ToString(CultureInfo.InvariantCulture)
                + ". Este máximo es un límite de seguridad de la interfaz, no una limitación matemática del simulador:");
            if (linea is null)
            {
                cantidad = 0;
                return false;
            }

            if (string.IsNullOrWhiteSpace(linea))
            {
                _salida.WriteLine("La cantidad no puede estar vacía.");
                continue;
            }

            if (!int.TryParse(linea.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out cantidad))
            {
                _salida.WriteLine("La cantidad contiene caracteres que no forman un número entero.");
                continue;
            }

            if (cantidad < 0)
            {
                _salida.WriteLine("La cantidad no puede ser negativa.");
                continue;
            }

            if (cantidad == 0)
            {
                _salida.WriteLine("La cantidad no puede ser cero.");
                continue;
            }

            if (cantidad > ParametrosDeConsola.LimiteDeEntregas)
            {
                _salida.WriteLine("La cantidad supera el límite de la interfaz, que es "
                    + ParametrosDeConsola.LimiteDeEntregas.ToString(CultureInfo.InvariantCulture) + ".");
                continue;
            }

            return true;
        }
    }

    private bool TryLeerSemilla(out int semilla)
    {
        while (true)
        {
            string? linea = LeerLinea("Semilla (Enter para usar " + ParametrosDeConsola.SemillaPredeterminada.ToString(CultureInfo.InvariantCulture) + "):");
            if (linea is null)
            {
                semilla = 0;
                return false;
            }

            if (string.IsNullOrWhiteSpace(linea))
            {
                semilla = ParametrosDeConsola.SemillaPredeterminada;
                return true;
            }

            if (int.TryParse(linea.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out semilla))
            {
                return true;
            }

            _salida.WriteLine("La semilla debe ser un número entero.");
        }
    }

    private bool TryLeerGrado(out int grado)
    {
        IReadOnlyList<ConfiguracionMedicion> opciones = OpcionesDeGrado(Environment.ProcessorCount);
        while (true)
        {
            _salida.WriteLine("Grado máximo de paralelismo.");
            _salida.WriteLine("El grado máximo no representa necesariamente la cantidad efectiva de hilos.");
            _salida.WriteLine("Enter para usar " + ParametrosDeConsola.GradoPredeterminado.ToString(CultureInfo.InvariantCulture) + ", la configuración predeterminada de .NET.");
            for (int indice = 0; indice < opciones.Count; indice++)
            {
                _salida.WriteLine((indice + 1).ToString(CultureInfo.InvariantCulture) + ". " + opciones[indice].Nombre);
            }

            string? linea = LeerLinea("Seleccione un grado:");
            if (linea is null)
            {
                grado = 0;
                return false;
            }

            if (string.IsNullOrWhiteSpace(linea))
            {
                grado = ParametrosDeConsola.GradoPredeterminado;
                return true;
            }

            if (int.TryParse(linea.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int indiceElegido)
                && indiceElegido >= 1
                && indiceElegido <= opciones.Count)
            {
                grado = opciones[indiceElegido - 1].GradoMaximoParalelismo ?? ParametrosDeConsola.GradoPredeterminado;
                return true;
            }

            _salida.WriteLine("Esa opción de grado no es válida. Elija un número de la lista o pulse Enter.");
        }
    }

    private string? LeerLinea(string solicitud)
    {
        _salida.WriteLine(solicitud);
        return _entrada.ReadLine();
    }

    private void InformarFinDeEntrada()
    {
        _salida.WriteLine("Se cerró el flujo de entrada. La aplicación termina.");
    }
}
