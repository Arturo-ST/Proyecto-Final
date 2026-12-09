# Arquitectura

La aplicación es una consola en C# con cuatro capas separadas. Cada capa tiene su carpeta y su espacio de nombres. No comparten responsabilidades.

| Capa | Carpeta | Responsabilidad |
| --- | --- | --- |
| Modelos | `CodigoFuente/SimuladorEntregas/Modelos` | Entidades del dominio |
| Servicios | `CodigoFuente/SimuladorEntregas/Servicios` | Operaciones del simulador |
| Mediciones | `CodigoFuente/SimuladorEntregas/Mediciones` | Registro de tiempos de ejecución |
| Informes | `CodigoFuente/SimuladorEntregas/Informes` | Presentación de resultados |

`Program.cs` es el punto de entrada. Las pruebas viven en `Pruebas/SimuladorEntregas.Pruebas` y referencian el proyecto de consola.

El modelo de una entrega está en `Modelos`: `Tramo`, `Escenario` y `ResultadoEntrega`. `Servicios/GeneradorEscenarios` crea los escenarios a partir de una semilla y del identificador de cada simulación, para reutilizarlos en la ejecución secuencial y en la paralela. Los cálculos de tiempo usan segundos enteros.

La ejecución de la simulación y los informes todavía no están implementados. `CapaMediciones` y `CapaInformes` reservan esas capas.
