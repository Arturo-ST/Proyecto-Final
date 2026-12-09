# Simulador de tiempos de entrega

Proyecto final de Programación Paralela. La solución compara, en una etapa posterior, los tiempos de una simulación de entregas.

El modelo de cada entrega está definido: tres tramos, tráfico reproducible y tiempo total en segundos enteros. La simulación secuencial y la paralela recorren los mismos escenarios generados de antemano y calculan los mismos indicadores. La medición de tiempos y la comparación de rendimiento todavía no están implementadas.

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
