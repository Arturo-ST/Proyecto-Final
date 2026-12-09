# Arquitectura

La aplicación es una consola en C# con cuatro capas separadas. Cada capa tiene su carpeta y su espacio de nombres. No comparten responsabilidades.

| Capa | Carpeta | Responsabilidad |
| --- | --- | --- |
| Modelos | `CodigoFuente/SimuladorEntregas/Modelos` | Entidades del dominio |
| Servicios | `CodigoFuente/SimuladorEntregas/Servicios` | Operaciones del simulador |
| Mediciones | `CodigoFuente/SimuladorEntregas/Mediciones` | Registro de tiempos de ejecución |
| Informes | `CodigoFuente/SimuladorEntregas/Informes` | Presentación de resultados |

`Program.cs` es el punto de entrada. Las pruebas viven en `Pruebas/SimuladorEntregas.Pruebas` y referencian el proyecto de consola.

La simulación de tiempos de entrega se implementará en una etapa posterior. Las clases `CapaModelos`, `CapaServicios`, `CapaMediciones` y `CapaInformes` solo reservan cada capa.
