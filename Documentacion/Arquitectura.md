# Arquitectura

La aplicación es una consola en C# con cuatro capas separadas. Cada capa tiene su carpeta y su espacio de nombres. No comparten responsabilidades.

| Capa | Carpeta | Responsabilidad |
| --- | --- | --- |
| Modelos | `CodigoFuente/SimuladorEntregas/Modelos` | Entidades del dominio |
| Servicios | `CodigoFuente/SimuladorEntregas/Servicios` | Operaciones del simulador |
| Mediciones | `CodigoFuente/SimuladorEntregas/Mediciones` | Registro de tiempos de ejecución |
| Informes | `CodigoFuente/SimuladorEntregas/Informes` | Presentación de resultados |

`Program.cs` es el punto de entrada. Las pruebas viven en `Pruebas/SimuladorEntregas.Pruebas` y referencian el proyecto de consola.

El modelo de una entrega está en `Modelos`: `Tramo`, `Escenario` y `ResultadoEntrega`. `Servicios/GeneradorEscenarios` crea los escenarios a partir de una semilla y del identificador de cada simulación. Esos escenarios se generan antes de ejecutarlos y sirven tanto para el recorrido secuencial como para el paralelo. Los cálculos de tiempo usan segundos enteros.

`Servicios/SimulacionSecuencial` recorre una lista ya creada, de principio a fin. `Servicios/SimulacionParalela` reparte esa misma lista por entregas completas mediante `Parallel.For`. Ninguna de las dos genera escenarios ni vuelve a calcular el tráfico: ambas usan `Escenario.CalcularResultado` y `AcumuladorResultados.Agregar`.

`AcumuladorResultados` suma conteos y segundos en un `long`, y guarda el mínimo y el máximo. Cada trabajador paralelo tiene su propio acumulador. Al cerrar su partición, lo incorpora al acumulador global con `Combinar`, dentro de un `lock` que solo cubre esa unión. `ResultadoSimulacion` calcula el promedio y los porcentajes una sola vez, cuando el recorrido ya terminó. Una entrega de hasta 1800 segundos es rápida. Una entrega superior a 2700 segundos es demorada.

`Servicios/ValidadorResultados` compara los nueve indicadores numéricos de dos resultados. `DiferenciaResultado` guarda el nombre y los dos valores originales, y `ResultadoValidacion` informa si coinciden a partir de la lista de diferencias. La lista que recibe cada simulación es de solo lectura en la interfaz, pero no debe modificarse mientras dura el recorrido.

`Mediciones/MedidorRendimiento` cronometra solo la llamada a `Ejecutar`, con `Stopwatch.Elapsed.TotalMilliseconds`. La generación de escenarios, el calentamiento, la validación y el cálculo de estadísticas quedan fuera del intervalo. `ValidadorResultados` compara cada ejecución con el resultado secuencial de referencia de la misma lista. `EstadisticasMedicion` resume las repeticiones; la mediana es la medida de comparación. El speedup, la eficiencia nominal y la reducción porcentual se calculan con esas medianas. El grado máximo no se interpreta como hilos ni núcleos realmente usados.

`Informes` presenta y coordina. No vuelve a implementar los algoritmos ni las fórmulas. `MenuConsola` lee por `TextReader` y escribe por `TextWriter`, en un ciclo, sin `Console.Clear` ni `Console.ReadKey`. `EjecutorDeSimulacion` genera una lista y ejecuta las dos simulaciones sobre ella; el cronómetro cubre solo `Ejecutar`. `FormateadorResultados` convierte indicadores, duraciones y barras a texto. `InformeSimulacion`, `InformeRendimiento` e `InformeModelo` arman cada vista. Una corrida del menú muestra tiempos individuales y lo dice; el speedup oficial sigue siendo el de las cinco repeticiones.

`ProtectorDeResultados` resuelve las rutas contra el directorio de trabajo e impide escribir en `Documentacion/Resultados` y en una carpeta que ya tenga CSV de resultados. `AplicacionDeMedicion` atiende `--medir`, rechaza el destino antes de medir y guarda en una subcarpeta nueva. `EscritorResultadosCsv` abre cada archivo con `FileMode.CreateNew` y después escribe el contenido. Una `IOException` de esa apertura, si el archivo ya existe, se informa como colisión y no lo reemplaza. `UnauthorizedAccessException` no deriva de `IOException`: un fallo de permisos, en la resolución de la ruta o en la exportación, se captura aparte, se explica en la consola y la aplicación sigue. Si el contenido falla después de abrir el archivo, ese archivo puede quedar incompleto y no se borra. `Program.cs` solo distingue el menú del argumento `--medir`.

`InformacionEntorno.EjecutarProceso` lee la salida estándar y la de error a la vez. Si el proceso auxiliar supera el tiempo máximo, se termina y el dato queda no disponible. Antes, la lectura síncrona de stdout ocurría antes de `WaitForExit`, así que ese límite no se evaluaba mientras el proceso seguía abierto y stderr podía llenar el búfer.

`MedidorRendimiento` admite un delegado opcional para que una prueba sustituya el resultado de una ejecución. La aplicación lo deja en nulo. Si la validación falla en el calentamiento o en una repetición medida, ese tamaño no agrega filas de speedup, eficiencia ni reducción.

`EscritorResultadosCsv` escribe semilla y repeticiones una sola vez en las exportaciones nuevas. Un nulo de una diferencia se escribe `nulo`, porque `Convert.ToString` con cultura devuelve cadena vacía y el operador `??` no lo detectaba. Los campos con retorno de carro se citan, igual que los que tienen coma, comilla o salto de línea. Los CSV del 9 de diciembre de 2026 no se regeneran.

Los CSV del 9 de diciembre de 2026 permanecen en `Documentacion/Resultados`. Las ejecuciones posteriores van a `Documentacion/Resultados/ejecuciones`. La bitácora está en `Documentacion/BitacoraDesarrollo.md`. El plan de pruebas está en `Documentacion/PlanDePruebas.md`.
