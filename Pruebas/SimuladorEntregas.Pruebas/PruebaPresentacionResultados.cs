using System.Globalization;
using SimuladorEntregas.Informes;
using SimuladorEntregas.Mediciones;
using SimuladorEntregas.Modelos;
using SimuladorEntregas.Servicios;

namespace SimuladorEntregas.Pruebas;

/// <summary>
/// Comprueba el formato, el menú y la protección de los CSV. No exige tiempos ni que la versión paralela sea más rápida.
/// </summary>
public class PruebaPresentacionResultados
{
    private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;

    [Fact]
    public void Indicadores_MuestranLosNueveConNombresComprensibles()
    {
        ResultadoSimulacion resultado = SeisEscenarios();
        IReadOnlyList<FormateadorResultados.FilaDeIndicador> filas = FormateadorResultados.Indicadores(resultado);

        Assert.Equal(9, filas.Count);
        Assert.Equal("Cantidad de entregas", filas[0].Nombre);
        Assert.Equal("6", filas[0].Texto);
        Assert.Equal("Suma total de segundos", filas[1].Nombre);
        Assert.StartsWith("13920 segundos (", filas[1].Texto, StringComparison.Ordinal);
        Assert.Equal("Tiempo mínimo", filas[2].Nombre);
        Assert.Equal("1500 segundos (25 minutos y 0 segundos)", filas[2].Texto);
        Assert.Equal("Tiempo máximo", filas[3].Nombre);
        Assert.Equal("3000 segundos (50 minutos y 0 segundos)", filas[3].Texto);
        Assert.Equal("Entregas de hasta 30 minutos", filas[4].Nombre);
        Assert.Equal("2", filas[4].Texto);
        Assert.Equal("Entregas superiores a 45 minutos", filas[5].Nombre);
        Assert.Equal("2", filas[5].Texto);
        Assert.Equal("Promedio", filas[6].Nombre);
        Assert.Equal("2320.00 segundos (38 minutos y 40 segundos)", filas[6].Texto);
        Assert.Equal("Porcentaje de entregas de hasta 30 minutos", filas[7].Nombre);
        Assert.Equal("33.33%", filas[7].Texto);
        Assert.Equal("Porcentaje de entregas superiores a 45 minutos", filas[8].Nombre);
        Assert.Equal("33.33%", filas[8].Texto);
    }

    [Fact]
    public void TiempoAcumulado_NoSeReiniciaAlPasarDe24Horas()
    {
        string noventaMil = FormateadorResultados.FormatearTiempoAcumulado(90_000);
        string cienMil = FormateadorResultados.FormatearTiempoAcumulado(100_000);

        Assert.Equal("90000 segundos (25 horas, 0 minutos y 0 segundos)", noventaMil);
        Assert.Equal("100000 segundos (27 horas, 46 minutos y 40 segundos)", cienMil);
        Assert.DoesNotContain("03:46:40", cienMil, StringComparison.Ordinal);
        Assert.DoesNotContain("01:00:00", noventaMil, StringComparison.Ordinal);
    }

    [Fact]
    public void Porcentajes_SeMuestranConDosDecimalesSinRedondearElValorGuardado()
    {
        ResultadoSimulacion resultado = SeisEscenarios();
        double esperado = (double)2 / 6 * 100.0;

        Assert.Equal(esperado, resultado.PorcentajeEntregasHasta30Minutos);
        Assert.NotEqual(33.33, resultado.PorcentajeEntregasHasta30Minutos);
        Assert.Equal("33.33%", resultado.TextoPorcentajeEntregasHasta30Minutos);
        Assert.Contains("33.33%", Capturar(SeisEscenarios(), SeisEscenarios(), 6, -1, 1, 1), StringComparison.Ordinal);
    }

    [Fact]
    public void ValoresNulos_SePresentanComoNoAplicable()
    {
        var vacio = new ResultadoSimulacion(0, 0, null, null, 0, 0);
        IReadOnlyList<FormateadorResultados.FilaDeIndicador> filas = FormateadorResultados.Indicadores(vacio);

        Assert.Equal("0", filas[0].Texto);
        Assert.Equal("0 segundos (0 horas, 0 minutos y 0 segundos)", filas[1].Texto);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, filas[2].Texto);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, filas[3].Texto);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, filas[6].Texto);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, filas[7].Texto);
        Assert.Equal(ResultadoSimulacion.TextoNoAplicable, filas[8].Texto);
    }

    [Fact]
    public void ValidacionAprobada_InformaCoincidenciaYCantidadEsperada()
    {
        string texto = Capturar(SeisEscenarios(), SeisEscenarios(), 6, 2, 4, 3);

        Assert.Contains("Estado: Aprobada", texto, StringComparison.Ordinal);
        Assert.Contains("Indicadores comparados: 9", texto, StringComparison.Ordinal);
        Assert.Contains("Diferencias: 0", texto, StringComparison.Ordinal);
        Assert.Contains("Cantidad de entregas esperada: 6", texto, StringComparison.Ordinal);
        Assert.Contains("Los resultados coinciden. Validación aprobada.", texto, StringComparison.Ordinal);
    }

    [Fact]
    public void ValidacionFallida_NoPublicaIndicadoresComparativos()
    {
        ResultadoSimulacion secuencial = new(10_000, 21_000_030, 2000, 2200, 0, 0);
        ResultadoSimulacion paralela = new(10_000, 21_000_045, 2000, 2200, 0, 0);
        string texto = Capturar(secuencial, paralela, 10_000, 4, 3, 2);
        string diferencias = Seccion(texto, "Diferencias encontradas:", "Rendimiento computacional de esta demostración");

        Assert.Contains("Estado: No aprobada", texto, StringComparison.Ordinal);
        Assert.Contains("La validación no fue aprobada. Speedup, eficiencia nominal, reducción porcentual y diferencia absoluta no se publican.", texto, StringComparison.Ordinal);
        Assert.DoesNotContain("Speedup:", texto, StringComparison.Ordinal);
        Assert.Contains("PromedioSegundos", diferencias, StringComparison.Ordinal);
        Assert.Contains(FormateadorResultados.FormatearValorOriginal(secuencial.PromedioSegundos), diferencias, StringComparison.Ordinal);
        Assert.Contains(FormateadorResultados.FormatearValorOriginal(paralela.PromedioSegundos), diferencias, StringComparison.Ordinal);
        Assert.NotEqual(secuencial.TextoPromedioSegundos, paralela.TextoPromedioSegundos is null ? "" : FormateadorResultados.FormatearValorOriginal(paralela.PromedioSegundos));
        Assert.Equal("2100.00", secuencial.TextoPromedioSegundos);
        Assert.Equal("2100.00", paralela.TextoPromedioSegundos);
    }

    [Fact]
    public void Diferencias_MuestranNuloDistintoDeCero()
    {
        var vacio = new ResultadoSimulacion(0, 0, null, null, 0, 0);
        var cero = new ResultadoSimulacion(1, 0, 0, 0, 1, 0);
        string texto = Capturar(vacio, cero, 1, -1, 1, 1);
        string diferencias = Seccion(texto, "Diferencias encontradas:", "Rendimiento computacional de esta demostración");

        Assert.Contains("TiempoMinimoSegundos", diferencias, StringComparison.Ordinal);
        Assert.Contains("Valor secuencial: nulo", diferencias, StringComparison.Ordinal);
        Assert.Contains("Valor paralelo: 0", diferencias, StringComparison.Ordinal);
        Assert.DoesNotContain("No aplicable", diferencias, StringComparison.Ordinal);
    }

    [Fact]
    public void SpeedupMenorQueUno_YReduccionNegativa_SeConservan()
    {
        string texto = Capturar(SeisEscenarios(), SeisEscenarios(), 6, -1, 10, 20);
        string secuencial = Linea(texto, "Secuencial [");
        string paralela = Linea(texto, "Paralela   [");

        Assert.Contains("Medición individual de demostración. No es la mediana del experimento oficial de cinco repeticiones.", texto, StringComparison.Ordinal);
        Assert.Contains("Speedup: 0.5000", texto, StringComparison.Ordinal);
        Assert.Contains("Reducción porcentual: -100.0000 %", texto, StringComparison.Ordinal);
        Assert.Contains("Eficiencia nominal: No aplicable", texto, StringComparison.Ordinal);
        Assert.Contains("Diferencia absoluta: 10.0000 ms", texto, StringComparison.Ordinal);
        Assert.True(paralela.Count(caracter => caracter == '#') > secuencial.Count(caracter => caracter == '#'));
    }

    [Fact]
    public void EficienciaNominal_PuedeSuperar100YLaBarraNoSuponeQueLaParalelaSeaMasRapida()
    {
        string texto = Capturar(SeisEscenarios(), SeisEscenarios(), 6, 1, 10, 8);
        string secuencial = Linea(texto, "Secuencial [");
        string paralela = Linea(texto, "Paralela   [");

        Assert.Contains("Speedup: 1.2500", texto, StringComparison.Ordinal);
        Assert.Contains("Eficiencia nominal: 125.0000 %", texto, StringComparison.Ordinal);
        Assert.Contains("Reducción porcentual: 20.0000 %", texto, StringComparison.Ordinal);
        Assert.True(secuencial.Count(caracter => caracter == '#') > paralela.Count(caracter => caracter == '#'));
    }

    [Fact]
    public void DenominadorCero_SigueLasReglasDeResultadoMedicion()
    {
        string paralelaCero = Capturar(SeisEscenarios(), SeisEscenarios(), 6, 4, 10, 0);
        string secuencialCero = Capturar(SeisEscenarios(), SeisEscenarios(), 6, 4, 0, 5);

        Assert.Contains("Speedup: No aplicable", paralelaCero, StringComparison.Ordinal);
        Assert.Contains("Eficiencia nominal: No aplicable", paralelaCero, StringComparison.Ordinal);
        Assert.Contains("Reducción porcentual: 100.0000 %", paralelaCero, StringComparison.Ordinal);
        Assert.Contains("Speedup: 0.0000", secuencialCero, StringComparison.Ordinal);
        Assert.Contains("Reducción porcentual: No aplicable", secuencialCero, StringComparison.Ordinal);
        Assert.Contains("Eficiencia nominal: 0.0000 %", secuencialCero, StringComparison.Ordinal);
    }

    [Fact]
    public void GradosDelMenu_NoSeRepitenYRespetanElPlan()
    {
        Assert.Equal([1, 2, 4, -1], Grados(4));
        Assert.Equal([1, 2, 4, 8, -1], Grados(8));
        Assert.Equal([1, 2, 4, 8, 12, -1], Grados(12));
    }

    [Fact]
    public void OpcionIncorrecta_NoCierraYElModeloVuelveAlMenu()
    {
        string texto = EjecutarMenu("xyz\n6\n0\n");

        Assert.Contains("Opción no reconocida. Escriba un número del menú.", texto, StringComparison.Ordinal);
        Assert.Contains("Tiempos base", texto, StringComparison.Ordinal);
        Assert.Contains("60%", texto, StringComparison.Ordinal);
        Assert.Contains("foreach", texto, StringComparison.Ordinal);
        Assert.Contains("Parallel.For", texto, StringComparison.Ordinal);
        Assert.Contains("Hasta luego.", texto, StringComparison.Ordinal);
        Assert.Equal(3, Contar(texto, "Seleccione una opción:"));
    }

    [Fact]
    public void CantidadPersonalizadaInvalida_SeRechazaYLuegoAceptaUnaValida()
    {
        string texto = EjecutarMenu("4\n\nabc\n-5\n0\n1000001\n1\n\n\n0\n");

        Assert.Contains("La cantidad no puede estar vacía.", texto, StringComparison.Ordinal);
        Assert.Contains("La cantidad contiene caracteres que no forman un número entero.", texto, StringComparison.Ordinal);
        Assert.Contains("La cantidad no puede ser negativa.", texto, StringComparison.Ordinal);
        Assert.Contains("La cantidad no puede ser cero.", texto, StringComparison.Ordinal);
        Assert.Contains("La cantidad supera el límite de la interfaz, que es 1000000.", texto, StringComparison.Ordinal);
        Assert.Contains("Semilla: 2026", texto, StringComparison.Ordinal);
        Assert.Contains("Grado máximo configurado: -1", texto, StringComparison.Ordinal);
        Assert.Contains("Eficiencia nominal: No aplicable", texto, StringComparison.Ordinal);
        Assert.Contains("Estado: Aprobada", texto, StringComparison.Ordinal);
        Assert.Contains("Hasta luego.", texto, StringComparison.Ordinal);
        Assert.True(Contar(texto, "Seleccione una opción:") >= 2);
    }

    [Fact]
    public void SemillaYGrado_AceptanLaSeleccionYRechazanTextoInvalido()
    {
        string texto = EjecutarMenu("4\n3\nabc\n1999\nno\n2\n0\n");

        Assert.Contains("La semilla debe ser un número entero.", texto, StringComparison.Ordinal);
        Assert.Contains("Esa opción de grado no es válida. Elija un número de la lista o pulse Enter.", texto, StringComparison.Ordinal);
        Assert.Contains("Semilla: 1999", texto, StringComparison.Ordinal);
        Assert.Contains("Grado máximo configurado: 2", texto, StringComparison.Ordinal);
        Assert.Contains("Hasta luego.", texto, StringComparison.Ordinal);
    }

    [Fact]
    public void Salir_TerminaSinEjecutarUnaSimulacion()
    {
        string texto = EjecutarMenu("0\n");

        Assert.Contains("Hasta luego.", texto, StringComparison.Ordinal);
        Assert.DoesNotContain("Informe operativo", texto, StringComparison.Ordinal);
        Assert.Equal(1, Contar(texto, "Seleccione una opción:"));
    }

    [Fact]
    public void FinDeEntrada_EnElMenuYDuranteLaCantidad_TerminaSinExcepcion()
    {
        string enElMenu = EjecutarMenu(string.Empty);
        string duranteLaCantidad = EjecutarMenu("4\n");

        Assert.Contains("Se cerró el flujo de entrada. La aplicación termina.", enElMenu, StringComparison.Ordinal);
        Assert.Contains("Se cerró el flujo de entrada. La aplicación termina.", duranteLaCantidad, StringComparison.Ordinal);
        Assert.DoesNotContain("Hasta luego.", enElMenu, StringComparison.Ordinal);
    }

    [Fact]
    public void ExperimentoCancelado_VuelveAlMenuSinMedir()
    {
        bool medido = false;
        string texto = EjecutarMenu("5\nno\n0\n", directorio: Path.GetTempPath(), medir: () =>
        {
            medido = true;
            throw new InvalidOperationException("No debía medir.");
        });

        Assert.False(medido);
        Assert.Contains("Experimento cancelado. Se vuelve al menú.", texto, StringComparison.Ordinal);
        Assert.Contains("Hasta luego.", texto, StringComparison.Ordinal);
    }

    [Fact]
    public void InformeDeRendimiento_IdentificaLaMenorMedianaYCuandoLaSecuencialEsMasRapida()
    {
        ResultadoMedicion secuencialLenta = Medicion(ConfiguracionMedicion.Secuencial(), 5);
        ResultadoMedicion paralelaRapida = Medicion(ConfiguracionMedicion.Paralela(-1), 2);
        string rapida = InformeRendimiento.DescribirMejorConfiguracion([secuencialLenta, paralelaRapida]);

        ResultadoMedicion secuencialRapida = Medicion(ConfiguracionMedicion.Secuencial(), 1);
        ResultadoMedicion paralelaLenta = Medicion(ConfiguracionMedicion.Paralela(2), 2);
        string lenta = InformeRendimiento.DescribirMejorConfiguracion([secuencialRapida, paralelaLenta]);

        Assert.Contains("La menor mediana paralela observada", rapida, StringComparison.Ordinal);
        Assert.DoesNotContain("más rápida que todas", rapida, StringComparison.Ordinal);
        Assert.Contains("La versión secuencial fue más rápida que todas las configuraciones paralelas.", lenta, StringComparison.Ordinal);
    }

    [Fact]
    public void TablaDelExperimento_ConservaSpeedupMenorQueUnoEficienciaAltaYGradoMenosUno()
    {
        var mediciones = new[]
        {
            Medicion(ConfiguracionMedicion.Secuencial(), 10),
            Medicion(ConfiguracionMedicion.Paralela(1), 8),
            Medicion(ConfiguracionMedicion.Paralela(-1), 20)
        };
        var experimento = new ResultadoExperimento(InformacionEntorno.Omitida(2026, 1), 2026, 1, mediciones, []);
        var salida = new StringWriter();
        InformeRendimiento.Escribir(salida, experimento);
        string texto = salida.ToString();

        Assert.Contains("125.0000 %", texto, StringComparison.Ordinal);
        Assert.Contains("-100.0000 %", texto, StringComparison.Ordinal);
        Assert.Contains("No aplicable", texto, StringComparison.Ordinal);
        Assert.Contains("Aprobada", texto, StringComparison.Ordinal);
    }

    [Fact]
    public void UnaSimulacionReal_RecorreLaCantidadPedidaYApruebaLaValidacion()
    {
        PresentacionDeSimulacion presentacion = new EjecutorDeSimulacion().Ejecutar(30, 2026, -1);

        Assert.Equal(30, presentacion.Secuencial.CantidadEntregas);
        Assert.Equal(30, presentacion.Paralela.CantidadEntregas);
        Assert.True(presentacion.Validacion.Coinciden);
        Assert.True(presentacion.CantidadEsperadaCoincide);
        Assert.True(presentacion.MilisegundosSecuenciales >= 0);
        Assert.True(presentacion.MilisegundosParalelos >= 0);
        Assert.Null(ResultadoMedicion.CalcularEficienciaNominal(
            ResultadoMedicion.CalcularSpeedup(presentacion.MilisegundosSecuenciales, presentacion.MilisegundosParalelos),
            presentacion.GradoMaximoParalelismo));
    }

    [Fact]
    public void CarpetaHistoricaYCarpetaOcupada_SeRechazanSinMedirNiSobrescribir()
    {
        string temporal = DirectorioTemporal();
        try
        {
            string historica = ProtectorDeResultados.CarpetaHistorica(temporal);
            Directory.CreateDirectory(historica);
            string archivoHistorico = Path.Combine(historica, ProtectorDeResultados.NombreMediciones);
            File.WriteAllText(archivoHistorico, "historico");

            string ocupada = Path.Combine(temporal, "ocupada");
            Directory.CreateDirectory(ocupada);
            string archivoOcupado = Path.Combine(ocupada, ProtectorDeResultados.NombreEntorno);
            File.WriteAllText(archivoOcupado, "ocupado");

            bool medido = false;
            ResultadoExperimento Medir()
            {
                medido = true;
                return ExperimentoPequeno();
            }

            var salida = new StringWriter();
            int codigoHistorico = AplicacionDeMedicion.Ejecutar(["--medir", historica], salida, temporal, Medir, new DateTimeOffset(2026, 12, 9, 20, 0, 0, TimeSpan.Zero));
            int codigoOcupado = AplicacionDeMedicion.Ejecutar(["--medir", ocupada], salida, temporal, Medir, new DateTimeOffset(2026, 12, 9, 20, 0, 0, TimeSpan.Zero));

            Assert.Equal(1, codigoHistorico);
            Assert.Equal(1, codigoOcupado);
            Assert.False(medido);
            Assert.Equal("historico", File.ReadAllText(archivoHistorico));
            Assert.Equal("ocupado", File.ReadAllText(archivoOcupado));
            Assert.Contains("conserva los CSV históricos", salida.ToString(), StringComparison.Ordinal);
            Assert.Contains("no se sobrescriben", salida.ToString(), StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void DestinoNuevo_GuardaFueraDeLosCsvHistoricos()
    {
        string temporal = DirectorioTemporal();
        try
        {
            string historica = ProtectorDeResultados.CarpetaHistorica(temporal);
            Directory.CreateDirectory(historica);
            string archivoHistorico = Path.Combine(historica, ProtectorDeResultados.NombreMediciones);
            File.WriteAllText(archivoHistorico, "historico");

            var momento = new DateTimeOffset(2026, 12, 9, 20, 15, 0, TimeSpan.Zero);
            string nueva = ProtectorDeResultados.CarpetaNueva(temporal, momento);
            var salida = new StringWriter();
            int codigo = AplicacionDeMedicion.Ejecutar(["--medir"], salida, temporal, ExperimentoPequeno, momento);

            Assert.Equal(0, codigo);
            Assert.Equal("historico", File.ReadAllText(archivoHistorico));
            Assert.True(File.Exists(Path.Combine(nueva, ProtectorDeResultados.NombreMediciones)));
            Assert.True(File.Exists(Path.Combine(nueva, ProtectorDeResultados.NombreEntorno)));
            Assert.False(ProtectorDeResultados.EsCarpetaHistorica(nueva, temporal));
            Assert.Contains("Medición terminada. Validación aprobada.", salida.ToString(), StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void CarpetaConResultados_HaceElegirOtroNombre()
    {
        string temporal = DirectorioTemporal();
        try
        {
            var momento = new DateTimeOffset(2026, 12, 9, 21, 0, 0, TimeSpan.Zero);
            string primera = ProtectorDeResultados.CarpetaNueva(temporal, momento);
            Directory.CreateDirectory(primera);
            File.WriteAllText(Path.Combine(primera, ProtectorDeResultados.NombreMediciones), "ya existe");

            string segunda = ProtectorDeResultados.CarpetaNueva(temporal, momento);

            Assert.NotEqual(primera, segunda);
            Assert.EndsWith("-2", segunda, StringComparison.Ordinal);
            Assert.Equal("ya existe", File.ReadAllText(Path.Combine(primera, ProtectorDeResultados.NombreMediciones)));
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void MenuDeExperimento_NoTocaUnaCarpetaHistoricaPreparada()
    {
        string temporal = DirectorioTemporal();
        try
        {
            string historica = ProtectorDeResultados.CarpetaHistorica(temporal);
            Directory.CreateDirectory(historica);
            string archivoHistorico = Path.Combine(historica, ProtectorDeResultados.NombreMediciones);
            File.WriteAllText(archivoHistorico, "historico");

            string texto = EjecutarMenu("5\nS\n0\n", temporal, ExperimentoPequeno);

            Assert.Equal("historico", File.ReadAllText(archivoHistorico));
            Assert.Contains("Resultados guardados en:", texto, StringComparison.Ordinal);
            string[] copias = Directory.GetFiles(historica, ProtectorDeResultados.NombreMediciones, SearchOption.AllDirectories);
            Assert.Contains(copias, ruta => !ProtectorDeResultados.EsCarpetaHistorica(Path.GetDirectoryName(ruta)!, temporal));
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void Modelo_CoincideConLasConstantesImplementadas()
    {
        string texto = InformeModelo.Texto();

        Assert.Contains("Tramo 1, del centro a la avenida: 8 minutos.", texto, StringComparison.Ordinal);
        Assert.Contains("Tramo 2, de la avenida a la zona: 12 minutos.", texto, StringComparison.Ordinal);
        Assert.Contains("Tramo 3, de la zona al destino: 5 minutos.", texto, StringComparison.Ordinal);
        Assert.Contains("60%", texto, StringComparison.Ordinal);
        Assert.Contains("30%", texto, StringComparison.Ordinal);
        Assert.Contains("10%", texto, StringComparison.Ordinal);
        Assert.Contains("multiplicador 1.5", texto, StringComparison.Ordinal);
        Assert.Contains("(tiempo * 3) / 2", texto, StringComparison.Ordinal);
        Assert.Contains("hasta 30 minutos inclusive", texto, StringComparison.Ordinal);
        Assert.Contains("superior a 45 minutos", texto, StringComparison.Ordinal);
        Assert.Contains("lock", texto, StringComparison.Ordinal);
        Assert.Contains("duración simulada", texto, StringComparison.Ordinal);
        Assert.Contains("tiempo computacional", texto, StringComparison.Ordinal);
    }

    [Fact]
    public void CantidadDistintaDeLaSolicitada_NoPublicaIndicadoresComparativos()
    {
        ResultadoSimulacion resultado = SeisEscenarios();
        string texto = Capturar(resultado, resultado, 10, -1, 4, 2);

        Assert.Contains("Diferencias: 0", texto, StringComparison.Ordinal);
        Assert.Contains("La cantidad secuencial coincide con la esperada: no", texto, StringComparison.Ordinal);
        Assert.Contains("La cantidad paralela coincide con la esperada: no", texto, StringComparison.Ordinal);
        Assert.Contains("Los nueve indicadores coinciden, pero la cantidad no es la solicitada.", texto, StringComparison.Ordinal);
        Assert.Contains("La cantidad procesada no es la solicitada. Speedup, eficiencia nominal, reducción porcentual y diferencia absoluta no se publican.", texto, StringComparison.Ordinal);
        Assert.DoesNotContain("Speedup:", texto, StringComparison.Ordinal);
    }

    [Fact]
    public void Escritor_NoReemplazaUnArchivoExistente()
    {
        string temporal = DirectorioTemporal();
        try
        {
            string ruta = EscritorResultadosCsv.Escribir(temporal, ExperimentoPequeno());
            string original = File.ReadAllText(ruta);

            IOException excepcion = Assert.Throws<IOException>(() => EscritorResultadosCsv.Escribir(temporal, ExperimentoPequeno()));

            Assert.Contains("no se reemplaza", excepcion.Message, StringComparison.Ordinal);
            Assert.Equal(original, File.ReadAllText(ruta));
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void RutasRelativasYEquivalentes_SeNormalizanContraElDirectorioDeTrabajo()
    {
        string temporal = DirectorioTemporal();
        try
        {
            var momento = new DateTimeOffset(2026, 12, 9, 22, 0, 0, TimeSpan.Zero);
            DestinoDeResultados relativa = ProtectorDeResultados.Resolver("salida-relativa", temporal, momento);
            DestinoDeResultados historicaRelativa = ProtectorDeResultados.Resolver(
                Path.Combine("Documentacion", "Resultados"),
                temporal,
                momento);
            DestinoDeResultados historicaConRetorno = ProtectorDeResultados.Resolver(
                Path.Combine("Documentacion", "Resultados", "..", "Resultados") + Path.DirectorySeparatorChar,
                temporal,
                momento);

            Assert.True(relativa.Aceptado);
            Assert.Equal(Path.GetFullPath(Path.Combine(temporal, "salida-relativa")), relativa.Carpeta);
            Assert.False(historicaRelativa.Aceptado);
            Assert.False(historicaConRetorno.Aceptado);
            Assert.Contains("CSV históricos", historicaRelativa.Mensaje, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void RutaInvalidaYDestinoQueNoEsCarpeta_NoEjecutanElMedidor()
    {
        string temporal = DirectorioTemporal();
        try
        {
            string archivo = Path.Combine(temporal, "no-es-carpeta.txt");
            File.WriteAllText(archivo, "intacto");
            bool medido = false;
            ResultadoExperimento Medir()
            {
                medido = true;
                return ExperimentoPequeno();
            }

            var salida = new StringWriter();
            int codigoInvalido = AplicacionDeMedicion.Ejecutar(["--medir", "carpeta|invalida"], salida, temporal, Medir);
            int codigoArchivo = AplicacionDeMedicion.Ejecutar(["--medir", archivo], salida, temporal, Medir);
            string texto = salida.ToString();

            Assert.Equal(1, codigoInvalido);
            Assert.Equal(1, codigoArchivo);
            Assert.False(medido);
            Assert.Contains("No se pudo resolver la carpeta de destino.", texto, StringComparison.Ordinal);
            Assert.Contains("El destino indicado no es una carpeta.", texto, StringComparison.Ordinal);
            Assert.Equal("intacto", File.ReadAllText(archivo));
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void ErrorDeExportacion_SeInformaSinReemplazarElDestino()
    {
        string temporal = DirectorioTemporal();
        try
        {
            string archivo = Path.Combine(temporal, "ocupado-como-archivo.txt");
            File.WriteAllText(archivo, "intacto");
            var salida = new StringWriter();

            bool guardado = AplicacionDeMedicion.Guardar(archivo, ExperimentoPequeno(), temporal, salida, out string? ruta);

            Assert.False(guardado);
            Assert.Null(ruta);
            Assert.Contains("No se pudieron escribir los resultados.", salida.ToString(), StringComparison.Ordinal);
            Assert.Equal("intacto", File.ReadAllText(archivo));
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void OpcionCincoConfirmada_MideUnTamanoPequenoGuardaEInforma()
    {
        string temporal = DirectorioTemporal();
        try
        {
            string historica = ProtectorDeResultados.CarpetaHistorica(temporal);
            Directory.CreateDirectory(historica);
            string archivoHistorico = Path.Combine(historica, ProtectorDeResultados.NombreMediciones);
            File.WriteAllText(archivoHistorico, "historico");

            string texto = EjecutarMenu(
                "5\nS\n0\n",
                temporal,
                () => new MedidorRendimiento().Medir([8], repeticiones: 1, capturarEntorno: false));

            Assert.Contains("Ejecutando el experimento.", texto, StringComparison.Ordinal);
            Assert.Contains("Tamaño: 8 entregas", texto, StringComparison.Ordinal);
            Assert.Contains("Mediana", texto, StringComparison.Ordinal);
            Assert.Contains("Aprobada", texto, StringComparison.Ordinal);
            Assert.Contains("Resultados guardados en:", texto, StringComparison.Ordinal);
            Assert.Equal("historico", File.ReadAllText(archivoHistorico));
            string[] copias = Directory.GetFiles(historica, ProtectorDeResultados.NombreMediciones, SearchOption.AllDirectories);
            Assert.Contains(copias, ruta => !ProtectorDeResultados.EsCarpetaHistorica(Path.GetDirectoryName(ruta)!, temporal));
            Assert.Contains(copias, ruta => File.Exists(Path.Combine(Path.GetDirectoryName(ruta)!, ProtectorDeResultados.NombreEntorno)));
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void ResolucionSinPermiso_NoMideYDevuelveError()
    {
        string temporal = DirectorioTemporal();
        try
        {
            bool medido = false;
            var salida = new StringWriter();
            int codigo = AplicacionDeMedicion.Ejecutar(
                ["--medir", "libre"],
                salida,
                temporal,
                () =>
                {
                    medido = true;
                    return ExperimentoPequeno();
                },
                resolver: (_, _, _) => throw new UnauthorizedAccessException("acceso denegado"));

            Assert.Equal(1, codigo);
            Assert.False(medido);
            Assert.Contains("No se pudo resolver la carpeta de destino. acceso denegado", salida.ToString(), StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void ExportacionSinPermiso_InformaYNoTerminaDeFormaAbrupta()
    {
        string temporal = DirectorioTemporal();
        try
        {
            var salida = new StringWriter();
            bool guardado = AplicacionDeMedicion.Guardar(
                temporal,
                ExperimentoPequeno(),
                temporal,
                salida,
                out string? ruta,
                (_, _) => throw new UnauthorizedAccessException("acceso denegado"));

            Assert.False(guardado);
            Assert.Null(ruta);
            Assert.Contains("No se pudieron escribir los resultados. acceso denegado", salida.ToString(), StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void ComprobacionDeRutaEnGuardar_QuedaDentroDelManejoDeExcepciones()
    {
        string temporal = DirectorioTemporal();
        try
        {
            var salida = new StringWriter();
            bool guardado = AplicacionDeMedicion.Guardar(
                "carpeta|invalida",
                ExperimentoPequeno(),
                temporal,
                salida,
                out string? ruta);

            Assert.False(guardado);
            Assert.Null(ruta);
            Assert.Contains("No se pudieron escribir los resultados.", salida.ToString(), StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    [Fact]
    public void FalloDuranteLaEscritura_NoSeInformaComoColisionNiReemplazaLoYaCreado()
    {
        string temporal = DirectorioTemporal();
        try
        {
            string mediciones = Path.Combine(temporal, "mediciones.csv");
            IOException porEscritura = Assert.Throws<IOException>(() =>
                EscritorResultadosCsv.Escribir(
                    temporal,
                    ExperimentoPequeno(),
                    (_, _) => throw new IOException("fallo de escritura")));
            UnauthorizedAccessException porPermiso = Assert.Throws<UnauthorizedAccessException>(() =>
                EscritorResultadosCsv.Escribir(
                    Path.Combine(temporal, "otro"),
                    ExperimentoPequeno(),
                    (_, _) => throw new UnauthorizedAccessException("acceso denegado")));

            Assert.Equal("fallo de escritura", porEscritura.Message);
            Assert.DoesNotContain("ya existe", porEscritura.Message, StringComparison.Ordinal);
            Assert.Equal("acceso denegado", porPermiso.Message);
            Assert.True(File.Exists(mediciones));
            Assert.False(File.Exists(Path.Combine(temporal, "entorno.csv")));
            Assert.True(File.Exists(Path.Combine(temporal, "otro", "mediciones.csv")));
        }
        finally
        {
            Directory.Delete(temporal, recursive: true);
        }
    }

    private static ResultadoSimulacion SeisEscenarios()
    {
        return new ResultadoSimulacion(6, 13920, 1500, 3000, 2, 2);
    }

    private static string Capturar(
        ResultadoSimulacion secuencial,
        ResultadoSimulacion paralela,
        int cantidad,
        int grado,
        double milisegundosSecuenciales,
        double milisegundosParalelos)
    {
        ResultadoValidacion validacion = new ValidadorResultados().Comparar(secuencial, paralela);
        var presentacion = new PresentacionDeSimulacion(
            cantidad,
            2026,
            grado,
            secuencial,
            paralela,
            validacion,
            milisegundosSecuenciales,
            milisegundosParalelos);
        var salida = new StringWriter();
        InformeSimulacion.Escribir(salida, presentacion);
        return salida.ToString();
    }

    private static string EjecutarMenu(string entrada, string? directorio = null, Func<ResultadoExperimento>? medir = null)
    {
        var salida = new StringWriter();
        var menu = new MenuConsola(new StringReader(entrada), salida, medirExperimento: medir, directorioDeTrabajo: directorio);
        menu.Ejecutar();
        return salida.ToString();
    }

    private static string Seccion(string texto, string inicio, string fin)
    {
        int desde = texto.IndexOf(inicio, StringComparison.Ordinal);
        int hasta = texto.IndexOf(fin, StringComparison.Ordinal);
        Assert.True(desde >= 0 && hasta > desde);
        return texto[desde..hasta];
    }

    private static string Linea(string texto, string prefijo)
    {
        foreach (string linea in texto.Split('\n'))
        {
            if (linea.TrimEnd('\r').StartsWith(prefijo, StringComparison.Ordinal))
            {
                return linea;
            }
        }

        throw new InvalidOperationException("No apareció la línea " + prefijo);
    }

    private static int Contar(string texto, string fragmento)
    {
        int cantidad = 0;
        int indice = 0;
        while ((indice = texto.IndexOf(fragmento, indice, StringComparison.Ordinal)) >= 0)
        {
            cantidad++;
            indice += fragmento.Length;
        }

        return cantidad;
    }

    private static int[] Grados(int procesadores)
    {
        var grados = new List<int>();
        foreach (ConfiguracionMedicion configuracion in MenuConsola.OpcionesDeGrado(procesadores))
        {
            grados.Add(configuracion.GradoMaximoParalelismo!.Value);
        }

        return grados.ToArray();
    }

    private static ResultadoMedicion Medicion(ConfiguracionMedicion configuracion, double milisegundos)
    {
        return ResultadoMedicion.Crear(10, configuracion, new EstadisticasMedicion([milisegundos]), 10, true, []);
    }

    private static ResultadoExperimento ExperimentoPequeno()
    {
        return new ResultadoExperimento(
            InformacionEntorno.Omitida(2026, 1),
            2026,
            1,
            [Medicion(ConfiguracionMedicion.Secuencial(), 1.5), Medicion(ConfiguracionMedicion.Paralela(-1), 1)],
            []);
    }

    private static string DirectorioTemporal()
    {
        string ruta = Path.Combine(Path.GetTempPath(), "simulador-entregas-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(ruta);
        return ruta;
    }
}
