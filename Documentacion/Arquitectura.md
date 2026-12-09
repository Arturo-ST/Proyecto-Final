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

El informe final por consola todavía no está implementado. `CapaInformes` reserva esa capa. Los CSV del experimento quedan en `Documentacion/Resultados`. La bitácora está en `Documentacion/BitacoraDesarrollo.md`.
