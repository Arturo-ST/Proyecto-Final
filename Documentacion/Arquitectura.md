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

`Servicios/SimulacionSecuencial` recorre una lista ya creada. No genera escenarios. `AcumuladorResultados` suma conteos y segundos en un `long`, y guarda el mínimo y el máximo. `ResultadoSimulacion` calcula después el promedio y los porcentajes. Una entrega de hasta 1800 segundos es rápida. Una entrega superior a 2700 segundos es demorada. El acumulador puede combinarse con otro para reutilizarlo en la versión paralela.

La ejecución paralela, la medición de tiempos y los informes todavía no están implementados. `CapaMediciones` y `CapaInformes` reservan esas capas. La bitácora está en `Documentacion/BitacoraDesarrollo.md`.
