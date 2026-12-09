# Simulador de tiempos de entrega

Proyecto final de Programación Paralela. La solución compara, en una etapa posterior, los tiempos de una simulación de entregas.

El modelo de cada entrega está definido: tres tramos, tráfico reproducible y tiempo total en segundos enteros. La simulación secuencial y la paralela recorren los mismos escenarios generados de antemano. `ValidadorResultados` comprueba que sus nueve indicadores coincidan antes de medir el rendimiento. La medición de tiempos todavía no está implementada.

## Requisitos

- SDK de .NET 10

## Estructura

```
SimuladorEntregas/
├── CodigoFuente/SimuladorEntregas/
│   ├── Modelos/        Entidades del dominio
│   ├── Servicios/      Operaciones del simulador
│   ├── Mediciones/     Registro de tiempos de ejecución
│   ├── Informes/       Presentación de resultados
│   └── Program.cs      Punto de entrada
├── Pruebas/SimuladorEntregas.Pruebas/
├── Documentacion/
│   ├── Arquitectura.md
│   └── BitacoraDesarrollo.md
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

## Pruebas

```console
dotnet test
```
