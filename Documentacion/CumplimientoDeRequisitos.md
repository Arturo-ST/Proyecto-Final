# Cumplimiento de requisitos

Proyecto: Simulador de tiempos de entrega para una empresa de mensajería.

Este documento relaciona el mandato con el código, las pruebas y las evidencias que ya existen. No asigna una calificación.

## Entregables

| Requisito original | Implementación | Ubicación | Evidencia | Estado | Limitación |
| --- | --- | --- | --- | --- | --- |
| Código fuente | Solución de consola en C#, con modelos, servicios, mediciones e informes | `CodigoFuente/SimuladorEntregas`, `SimuladorEntregas.slnx` | Compilación Release con 0 errores y 0 advertencias | Cumplido | El informe en Word o PDF todavía no se genera |
| Instrucciones de ejecución | Clonación, restauración, compilación, menú, `--medir` y pruebas | `README.md`, `Documentacion/ManualDeUsuario.md` | Comandos contrastados con `SimuladorEntregas.slnx` y `Program.cs` | Cumplido | Quien clone debe ejecutar los comandos desde la raíz del repositorio |
| Informe breve | Borrador académico consolidado | `Documentacion/InformeFinal.md` | Revisión de esta etapa | Cumplido como borrador | Faltan datos de portada. El documento definitivo en Word o PDF queda para después |
| Demostración individual | Guía de 5 a 8 minutos, como propuesta de duración, usando resultados ya publicados | `Documentacion/GuiaDeDemostracion.md` | Las cuatro demostraciones de consola y los CSV del 9 de diciembre de 2026 | Preparada | La duración no es un requisito del profesor. La exposición oral todavía no se ha realizado |

## Simulación secuencial y paralela

| Requisito original | Implementación | Ubicación | Evidencia | Estado | Limitación |
| --- | --- | --- | --- | --- | --- |
| Versión secuencial | Recorre la lista con `foreach` y acumula cada `CalcularResultado` | `Servicios/SimulacionSecuencial.Ejecutar` | `PruebaSimulacionSecuencial`, `PruebaExtremosDeSimulacion` | Cumplido | No genera los escenarios: recibe la lista |
| Versión paralela con `Parallel.For` | `Parallel.For` de 0 a `escenarios.Count`, con inicialización local, cuerpo y reducción final | `Servicios/SimulacionParalela.Ejecutar` | `PruebaSimulacionParalela`, `PruebaExtremosDeSimulacion` | Cumplido | El grado máximo limita la concurrencia; no informa cuántos hilos se usaron |
| Procesar exactamente los mismos escenarios | `EjecutorDeSimulacion` y `MedidorRendimiento` generan la lista una vez y se la pasan a las dos versiones | `Informes/EjecutorDeSimulacion.Ejecutar`, `Mediciones/MedidorRendimiento.Medir` | `PruebaIntegracionDeFlujos`, pruebas de equivalencia | Cumplido | La interfaz `IReadOnlyList` no impide que otro código modifique la lista original |

## Indicadores

| Requisito original | Implementación | Ubicación | Evidencia | Estado | Limitación |
| --- | --- | --- | --- | --- | --- |
| Cantidad, suma en segundos, mínimo y máximo | `Agregar` actualiza `int`, `long` y mínimo y máximo anulables | `Modelos/AcumuladorResultados.Agregar` | Seis escenarios manuales: suma 13920, mínimo 1500, máximo 3000 | Cumplido | Con cero entregas, mínimo, máximo, promedio y porcentajes quedan sin valor |
| Entregas de hasta 30 minutos | Conteo cuando el tiempo es menor o igual a 1800 segundos, incluido 1800 | `AcumuladorResultados.Agregar`, constante `ResultadoSimulacion.LimiteEntregaRapidaSegundos` | Casos de 1800 y 1801 segundos | Cumplido | 30 minutos se interpreta como 1800 segundos, no como un reloj de 24 horas |
| Entregas superiores a 45 minutos | Conteo estricto cuando el tiempo es mayor que 2700 segundos | `AcumuladorResultados.Agregar`, constante `LimiteEntregaDemoradaSegundos` | 2700 no cuenta; 2760 sí cuenta | Cumplido | 2700 segundos es intermedio |
| Promedio y porcentajes | División en `double` al construir el resultado, después de la acumulación | `Modelos/ResultadoSimulacion` | `PruebaIndicadoresRelacionados` | Cumplido | El texto con dos decimales no modifica los valores acumulados |

## Paralelismo seguro

| Requisito original | Implementación | Ubicación | Evidencia | Estado | Limitación |
| --- | --- | --- | --- | --- | --- |
| Acumuladores locales | `localInit` crea un `AcumuladorResultados` por partición de `Parallel.For` | `SimulacionParalela.Ejecutar` | Pruebas de equivalencia con la versión secuencial | Cumplido | No se afirma que exista un acumulador por hilo físico |
| Combinación segura | `localFinally` llama a `Combinar` dentro de `lock` | `SimulacionParalela.Ejecutar`, `AcumuladorResultados.Combinar` | Mismos nueve indicadores en listas de 10 000, 100 000 y 1 000 000 | Cumplido | El `lock` protege la unión, no demuestra por sí solo la ausencia de toda carrera en el programa |
| Comparar ambas versiones | Nueve comparaciones exactas, sin cortocircuito y sin tolerancia | `Servicios/ValidadorResultados.Comparar` | `PruebaValidadorResultados`; las 105 filas históricas tienen `Validacion=Aprobada` | Cumplido | La igualdad de indicadores no mide rendimiento |

## Medición

| Requisito original | Implementación | Ubicación | Evidencia | Estado | Limitación |
| --- | --- | --- | --- | --- | --- |
| `Stopwatch`, sin preparación ni impresión | `Stopwatch` rodea solo la llamada a `Ejecutar`; se lee `Elapsed.TotalMilliseconds` | `Mediciones/MedidorRendimiento` | `PruebaMedicionesRendimiento`, `PruebaMedidorDeExtremos` | Cumplido | Una ejecución del menú también cronometra solo `Ejecutar`, pero es una muestra individual |
| Calentamiento | Cada configuración se ejecuta una vez, sin cronómetro, y se valida | `MedidorRendimiento.Medir` | Pruebas del calentamiento; el CSV histórico describe el protocolo | Cumplido | El calentamiento no forma parte de la mediana |
| Al menos cinco mediciones | El experimento usa cinco repeticiones por configuración | `MedidorRendimiento`, constante de repeticiones 5 | `Documentacion/Resultados/mediciones.csv`: cinco columnas de muestras y 21 filas | Cumplido | El menú muestra una sola medición y lo declara |
| Mediana y speedup | La mediana de cinco valores es la muestra central ordenada. Speedup = mediana secuencial / mediana paralela | `Mediciones/EstadisticasMedicion`, `Mediciones/ResultadoMedicion` | Recálculo de las 21 filas, con 0 diferencias | Cumplido | Si la mediana paralela es 0, el speedup no se publica |
| 10 000, 100 000 y 1 000 000 | Esos tres tamaños son los oficiales | `Informes/ParametrosDeConsola.TamanosOficiales` | Tres bloques de siete filas en `mediciones.csv` | Cumplido | La opción personalizada acepta otros tamaños dentro del tope de la interfaz |
| Registrar procesador y núcleos lógicos | `InformacionEntorno.Capturar` consulta el procesador, los núcleos físicos informados por el sistema y los procesadores lógicos | `Mediciones/InformacionEntorno` | `entorno.csv`: i5-1235U, 10 núcleos físicos informados, 12 procesadores lógicos | Cumplido | `Environment.ProcessorCount` no se trata como cantidad de núcleos físicos. `Capturar` no está cubierto por una prueba de unidad |

## Contenidos que el mandato pide explicar

La explicación está en `Documentacion/ProgramacionParalela.md` y en `Documentacion/InformeFinal.md`. Cada tema señala el código correspondiente.

| Tema | Dónde se explica | Dónde se implementa | Estado | Limitación |
| --- | --- | --- | --- | --- |
| Descomposición de datos | Sección 6.1 de `ProgramacionParalela.md` | Índice de `Parallel.For` sobre la lista | Explicado | La unidad es la entrega completa, no el tramo |
| Agrupamiento de tareas | Sección 6.2 | Infraestructura de `Parallel.For` | Explicado | El código no elige el tamaño de cada partición |
| Mapeo de tareas | Sección 6.3 | `ParallelOptions.MaxDegreeOfParallelism` | Explicado | El tope no es la cantidad efectiva de hilos |
| Dependencias | Sección 6.4 | `Escenario.CalcularResultado` | Explicado | No se afirma independencia estadística de la muestra |
| Variables compartidas | Sección 6.5 | Lista, acumulador global, objeto de `lock` y opciones | Explicado | La lista se lee; el programa no la congela |
| Condiciones de carrera | Sección 6.6 | Estado local, `lock` y ausencia de escrituras a la lista en el bucle | Explicado | Las pruebas no demuestran que no pueda existir ninguna carrera |
| Reducción de resultados locales | Sección 6.7 | `AcumuladorResultados.Combinar` | Explicado | Promedios y porcentajes quedan fuera de la reducción |
| Costo de sincronización | Sección 6.9 | Un `lock` por partición al final | Explicado | El costo no se midió por separado |
| Uso de memoria | Sección 6.8 | Lista de escenarios y acumuladores locales | Explicado | No se midió el consumo de memoria del experimento |
| Speedup | `AnalisisDeResultados.md` | `ResultadoMedicion.CalcularSpeedup` | Explicado con los CSV | El speedup observado no es proporcional al grado |
| Ley de Amdahl | `ProgramacionParalela.md` y el informe | Fórmula ilustrativa, fracción 0.90 y grado 4 | Explicado como ejemplo | La fracción 0.90 no se midió |
| Localidad de caché | Sección 6.9, como contenido complementario | No hay un mecanismo propio de caché | Comentado | No hay medición de fallos de caché |

## Evidencia experimental que no se vuelve a generar

Las 105 mediciones cronometradas y las cuatro demostraciones de consola permanecen como evidencia histórica. Sus archivos son `Documentacion/Resultados/mediciones.csv` y `Documentacion/Resultados/entorno.csv`. Esta etapa comprobó sus SHA-256 y recalculó las estadísticas. No los modificó.
