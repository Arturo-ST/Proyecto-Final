# Simulador de tiempos de entrega

Proyecto final de Programación Paralela. La consola ejecuta la simulación, compara los dos algoritmos, muestra los indicadores de las entregas y puede lanzar el experimento de rendimiento.

El modelo de cada entrega está definido: tres tramos, tráfico reproducible y tiempo total en segundos enteros. La simulación secuencial y la paralela recorren los mismos escenarios generados de antemano. `ValidadorResultados` comprueba que sus nueve indicadores coincidan. `MedidorRendimiento` mide el tiempo computacional con cinco repeticiones y calcula speedup, eficiencia nominal y reducción porcentual. El menú reutiliza ese modelo, el validador y el medidor.

## Requisitos

- SDK de .NET 10

## Estructura

```
SimuladorEntregas/
├── CodigoFuente/SimuladorEntregas/
│   ├── Modelos/        Entidades del dominio
│   ├── Servicios/      Operaciones del simulador
│   ├── Mediciones/     Tiempo computacional, speedup y eficiencia
│   ├── Informes/       Menú, formato y protección de los CSV
│   └── Program.cs      Punto de entrada
├── Pruebas/SimuladorEntregas.Pruebas/
├── Documentacion/
│   ├── Arquitectura.md
│   ├── BitacoraDesarrollo.md
│   └── Resultados/     CSV históricos; las ejecuciones nuevas van a Resultados/ejecuciones
└── README.md
```

## Compilar

```console
dotnet build
```

## Ejecutar

Desde la carpeta del repositorio:

```console
dotnet run --project CodigoFuente/SimuladorEntregas
```

El menú permanece abierto después de cada operación. La semilla predeterminada es 2026 y el grado máximo predeterminado es -1. Una simulación personalizada acepta entre 1 y 1.000.000 de entregas; ese tope es solo de la interfaz.

## Experimento de rendimiento

En Release y sin depurador, el argumento `--medir` conserva el experimento de cinco repeticiones. Sin carpeta de destino, los CSV nuevos se crean en `Documentacion/Resultados/ejecuciones`, en una subcarpeta con fecha y hora. No sustituyen a `mediciones.csv` ni a `entorno.csv` del 9 de diciembre de 2026.

```console
dotnet build -c Release
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build -- --medir
```

También se puede indicar otra carpeta:

```console
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build -- --medir CarpetaDestino
```

Si esa carpeta es `Documentacion/Resultados`, o si ya contiene `mediciones.csv`, `entorno.csv` o `fallos-validacion.csv`, el programa no mide y no escribe. Una ruta relativa se interpreta desde el directorio de trabajo. Una ruta no válida, o un destino que es un archivo, se rechaza antes de medir. El escritor crea cada CSV en exclusiva: si el archivo ya existe, no lo reemplaza. Hay que elegir una carpeta libre. La opción 5 del menú pide confirmación y usa siempre una subcarpeta nueva.

## Pruebas

```console
dotnet test
```

La estrategia, la matriz de cobertura y las pruebas agregadas en la etapa 8 están en `Documentacion/PlanDePruebas.md`.

Las exportaciones nuevas de `entorno.csv` escriben la semilla y las repeticiones una sola vez. El `entorno.csv` del 9 de diciembre de 2026 conserva la repetición de esas dos filas y no se reescribe. Un valor nulo en `fallos-validacion.csv` se escribe como `nulo`. Un campo con retorno de carro se encierra entre comillas.
