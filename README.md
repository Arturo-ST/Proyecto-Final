# Simulador de tiempos de entrega

Simulador de tiempos de entrega para una empresa de mensajería. Proyecto final de Programación Paralela.

La aplicación de consola genera escenarios de entrega, los procesa con una versión secuencial y con una versión paralela, compara sus indicadores y puede medir el tiempo de cómputo.

## Objetivo

Calcular, para el mismo conjunto de escenarios, la cantidad de entregas, la suma de segundos, el mínimo, el máximo, las entregas de hasta 30 minutos, las superiores a 45 minutos, el promedio y los porcentajes. La versión paralela usa `Parallel.For`, acumuladores locales y una combinación protegida. El experimento oficial compara ambas versiones con `Stopwatch`, calentamiento, cinco repeticiones, mediana y speedup.

## Modelo de simulación

Cada entrega tiene tres tramos de 480, 720 y 300 segundos. Un entero de 0 a 99 decide el tráfico de cada tramo: normal hasta 59, con multiplicador 1; moderado de 60 a 89, con multiplicador 1.5 mediante `(tiempo * 3) / 2`; congestionado de 90 a 99, con multiplicador 2. Las probabilidades del modelo son 60 %, 30 % y 10 %. El tiempo total es la suma entera de los tres tramos. Hasta 1800 segundos la entrega es rápida. Más de 2700 segundos es demorada. El valor 2700 no es demorado.

Hay 27 combinaciones. El mínimo del modelo es 1500 segundos, el máximo 3000 y el tiempo esperado 1875 segundos. La distribución teórica es 46.8 % rápidas, 52.5 % intermedias y 0.7 % demoradas. Es un modelo académico, no una predicción de tráfico real. La misma semilla y el mismo identificador reproducen el mismo escenario. Semillas o identificadores distintos no garantizan escenarios distintos.

## Características principales

- La lista de escenarios se genera una vez y la consumen los dos algoritmos.
- La suma usa `long`. El promedio y los porcentajes se calculan después de reunir los totales.
- `ValidadorResultados` compara los nueve indicadores con igualdad exacta.
- El cronómetro cubre solo `Ejecutar`. La preparación, la validación y la impresión quedan fuera.
- El grado máximo de paralelismo es un tope. No es la cantidad efectiva de hilos.
- Los CSV del 9 de diciembre de 2026 están protegidos. Una ejecución nueva no los reemplaza.

## Requisitos técnicos

- SDK de .NET 10. El proyecto usa el marco de destino `net10.0`.
- El experimento histórico se compiló con el SDK 10.0.301 y se ejecutó con el runtime .NET 10.0.9, en Release y sin depurador.
- Git, para clonar el repositorio.
- No hace falta instalar paquetes adicionales. Las pruebas usan xUnit 2.9.3 y `coverlet.collector` 6.0.4, restaurados con el proyecto.

## Estructura de carpetas

```
├── SimuladorEntregas.slnx
├── CodigoFuente/SimuladorEntregas/
│   ├── Modelos/        Entidades y acumuladores
│   ├── Servicios/      Generación, simulación y validación
│   ├── Mediciones/     Cronómetro, estadísticas y CSV
│   ├── Informes/       Menú, textos y protección de resultados
│   └── Program.cs
├── Pruebas/SimuladorEntregas.Pruebas/
├── Documentacion/
│   ├── Arquitectura.md
│   ├── ProgramacionParalela.md
│   ├── AnalisisDeResultados.md
│   ├── CumplimientoDeRequisitos.md
│   ├── PlanDePruebas.md
│   ├── ManualDeUsuario.md
│   ├── GuiaDeDemostracion.md
│   ├── InformeFinal.md
│   ├── BitacoraDesarrollo.md
│   └── Resultados/     mediciones.csv y entorno.csv históricos
└── README.md
```

Los comandos siguientes se ejecutan en la raíz del repositorio, donde está `SimuladorEntregas.slnx`.

## Instalación y clonación

```console
git clone https://github.com/Arturo-ST/Proyecto-Final.git
```

Entre en la carpeta creada por el clon y continúe desde ahí.

```console
dotnet restore
```

## Compilación

```console
dotnet build -c Release
```

La solución también compila sin `-c Release`. El experimento de rendimiento debe ejecutarse en Release.

## Ejecución interactiva

```console
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build
```

Ese comando usa la compilación Release anterior. Si todavía no existe, ejecute antes `dotnet build -c Release`.

El menú ofrece 10 000, 100 000 y 1 000 000 de entregas, una cantidad personalizada de 1 a 1 000 000, el experimento, la información del modelo y la salida. Enter en la semilla usa 2026. Enter en el grado usa -1.

## Ejecución del experimento

```console
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build -- --medir
```

Sin carpeta, los CSV nuevos se crean en `Documentacion/Resultados/ejecuciones`, dentro de una subcarpeta con fecha y hora. Si el nombre ya existe, se añade un sufijo.

```console
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build -- --medir CarpetaDestino
```

`CarpetaDestino` es un ejemplo de carpeta libre. Una ruta relativa se resuelve desde el directorio de trabajo. No use como destino `Documentacion/Resultados` ni ninguna carpeta que ya contenga `mediciones.csv`, `entorno.csv` o `fallos-validacion.csv`. Esas rutas se rechazan antes de medir. Un destino que es un archivo, o una ruta con caracteres no válidos, también se rechaza antes de medir. El escritor abre cada archivo con creación exclusiva: si el nombre ya existe, no lo reemplaza.

La opción 5 del menú pide la letra S y escribe siempre en una subcarpeta nueva. No pide una carpeta.

## Ejecución de pruebas

```console
dotnet test -c Release
```

`dotnet test`, sin configuración, también ejecuta la suite. El resultado esperado de la revisión de la etapa 9 es 202 aprobadas, 0 fallidas y 0 omitidas. El detalle está en [Documentacion/PlanDePruebas.md](Documentacion/PlanDePruebas.md).

## Interpretación básica de resultados

El informe de una simulación muestra los nueve indicadores de las entregas y el tiempo de una sola ejecución de cada algoritmo. Esa línea es una demostración individual. No es la mediana del experimento de cinco repeticiones.

En el experimento, la mediana de las cinco muestras es la medida de comparación. El speedup es la mediana secuencial dividida por la mediana paralela. La eficiencia nominal es ese speedup dividido por el grado máximo explícito, en porcentaje. El grado -1 no tiene eficiencia nominal, porque no aporta un denominador positivo conocido. La reducción porcentual compara las dos medianas. Una reducción negativa significa que la mediana paralela fue mayor.

Los valores históricos, ya calculados, están en [Documentacion/AnalisisDeResultados.md](Documentacion/AnalisisDeResultados.md) y en `Documentacion/Resultados`. No hace falta volver a medir para leerlos.

## Documentación

| Documento | Contenido |
| --- | --- |
| [Documentacion/ManualDeUsuario.md](Documentacion/ManualDeUsuario.md) | Uso de la consola |
| [Documentacion/Arquitectura.md](Documentacion/Arquitectura.md) | Capas y diagramas |
| [Documentacion/ProgramacionParalela.md](Documentacion/ProgramacionParalela.md) | Descomposición, reducción y costos |
| [Documentacion/AnalisisDeResultados.md](Documentacion/AnalisisDeResultados.md) | Tablas del experimento del 9 de diciembre de 2026 |
| [Documentacion/CumplimientoDeRequisitos.md](Documentacion/CumplimientoDeRequisitos.md) | Relación con el mandato |
| [Documentacion/GuiaDeDemostracion.md](Documentacion/GuiaDeDemostracion.md) | Propuesta de demostración |
| [Documentacion/InformeFinal.md](Documentacion/InformeFinal.md) | Borrador del informe |
| [Documentacion/BitacoraDesarrollo.md](Documentacion/BitacoraDesarrollo.md) | Registro de las etapas |

## Limitaciones

- El modelo no representa una operación real de mensajería.
- El tope de 1 000 000 de entregas pertenece a la interfaz, no a una limitación declarada de los algoritmos.
- Una corrida del menú no sustituye al experimento oficial.
- La eficiencia nominal no es la utilización medida del procesador.
- Las pruebas no demuestran la ausencia de todo error ni de toda condición de carrera.
- `Documentacion/Resultados/entorno.csv` conserva dos filas repetidas de semilla y de repeticiones. Las exportaciones posteriores escriben cada una una sola vez. El archivo histórico no se reescribe.
