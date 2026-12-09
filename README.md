# Simulador de tiempos de entrega

Proyecto final de Programación Paralela. La solución compara, en una etapa posterior, los tiempos de una simulación de entregas.

En esta etapa solo está creada la estructura del proyecto. La simulación todavía no está implementada.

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
