# Simulador de tiempos de entrega

Proyecto final de Programación Paralela. La solución compara, en una etapa posterior, los tiempos de una simulación de entregas.

El modelo de cada entrega está definido: tres tramos, tráfico reproducible y tiempo total en segundos enteros. La simulación secuencial y la paralela recorren los mismos escenarios generados de antemano. `ValidadorResultados` comprueba que sus nueve indicadores coincidan. `MedidorRendimiento` mide el tiempo computacional de esa ejecución y calcula speedup, eficiencia nominal y reducción porcentual. El informe final por consola todavía no está implementado.

## Requisitos

- SDK de .NET 10

## Estructura

```
SimuladorEntregas/
├── CodigoFuente/SimuladorEntregas/
│   ├── Modelos/        Entidades del dominio
│   ├── Servicios/      Operaciones del simulador
│   ├── Mediciones/     Tiempo computacional, speedup y eficiencia
│   ├── Informes/       Presentación de resultados
│   └── Program.cs      Punto de entrada
├── Pruebas/SimuladorEntregas.Pruebas/
├── Documentacion/
│   ├── Arquitectura.md
│   ├── BitacoraDesarrollo.md
│   └── Resultados/     CSV del experimento de rendimiento
└── README.md
```

## Compilar

```console
dotnet build
```

## Ejecutar

```console
dotnet run --project CodigoFuente/SimuladorEntregas
```

El experimento de rendimiento, en Release y sin depurador:

```console
dotnet build -c Release
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build -- --medir Documentacion/Resultados
```

## Pruebas

```console
dotnet test
```
