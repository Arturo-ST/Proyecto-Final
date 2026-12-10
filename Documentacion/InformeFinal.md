# Informe final

Borrador académico. No es todavía el documento de Word o PDF.

## Datos de portada pendientes de confirmar

| Dato | Estado |
| --- | --- |
| Nombre del estudiante | Pendiente de confirmar |
| Matrícula | Pendiente de confirmar |
| Asignatura y código oficial | Pendiente de confirmar. En el repositorio el trabajo se identifica como proyecto final de Programación Paralela |
| Docente | Pendiente de confirmar |
| Institución | Pendiente de confirmar |
| Fecha institucional de entrega | Pendiente de confirmar |
| Título | Simulador de tiempos de entrega para una empresa de mensajería |

No se completan esos datos por inferencia.

## Introducción

El trabajo implementa un simulador de tiempos de entrega y dos formas de resumir el mismo conjunto de escenarios: una secuencial y otra con `Parallel.For`. El resumen incluye cantidad, suma de segundos, mínimo, máximo, entregas de hasta 30 minutos, entregas superiores a 45 minutos, promedio y porcentajes. La comparación de resultados es exacta. El tiempo de cómputo se mide aparte, con calentamiento, cinco repeticiones y mediana.

## Planteamiento del problema

Hace falta procesar muchas entregas independientes y obtener un solo conjunto de indicadores. La versión paralela debe usar el mismo escenario que la secuencial, combinar totales parciales sin perder ni duplicar entregas y permitir una comparación de rendimiento que no mezcle la generación ni la impresión con el recorrido.

## Objetivos

- Implementar el modelo académico de tres tramos y tres niveles de tráfico.
- Recorrer la misma lista en forma secuencial y con `Parallel.For`.
- Acumular en local y reducir con una sección crítica limitada a la combinación.
- Validar los nueve indicadores.
- Medir 10000, 100000 y 1000000 simulaciones, con el procesador y los procesadores lógicos del equipo.
- Explicar descomposición, agrupamiento, mapeo, dependencias, estado compartido, carreras, reducción, sincronización, memoria, speedup y la ley de Amdahl.

## Fundamentos teóricos

La descomposición es por datos: una entrega es una unidad independiente. `Parallel.For` agrupa índices y .NET los mapea a sus recursos. El grado máximo es un tope, no un censo de hilos.

La reducción es asociativa para sumas, mínimos y máximos. Los promedios y los porcentajes no se reducen: se calculan al final.

El speedup usado es la razón entre medianas. La eficiencia nominal divide ese speedup por el grado explícito. La ley de Amdahl, en la forma

S(p) = 1 / ((1 - f) + f / p),

acota el speedup cuando una fracción del trabajo no se paraleliza. El ejemplo del proyecto usa f = 0.90 y p = 4, con resultado 40/13, aproximadamente 3.0769. Esa fracción es hipotética.

## Modelo matemático

Cada entrega suma tres tramos de 480, 720 y 300 segundos. El tráfico de cada tramo es un entero de 0 a 99. De 0 a 59 el multiplicador es 1. De 60 a 89 es 1.5, calculado con `(tiempo * 3) / 2`. De 90 a 99 es 2. El modelo asigna probabilidad 0.60, 0.30 y 0.10 a esos tres intervalos.

Las 27 combinaciones producen un mínimo de 1500 segundos, un máximo de 3000 y un valor esperado de 1875 segundos, es decir 31.25 minutos. La probabilidad teórica es 0.468 de entrega rápida, 0.525 de intermedia y 0.007 de demorada. Rápida significa menor o igual a 1800 segundos. Demorada significa estrictamente mayor que 2700. El valor 2700 es intermedio.

`GeneradorEscenarios` mezcla la semilla y el identificador en un entero de 64 bits y crea un `Random` para esa llamada. La misma pareja se puede repetir. Parejas distintas no tienen garantizado un escenario distinto.

En un millón de entregas con semilla 2026, el promedio observado fue 1875.23025 segundos. La diferencia absoluta con 1875 es 0.23025 segundos. Esa cercanía no demuestra independencia estadística perfecta. El modelo no predice el tráfico de una empresa real.

## Arquitectura

La consola separa modelos, servicios, mediciones e informes. `Programa` elige el menú o `--medir`. `EjecutorDeSimulacion` y `MedidorRendimiento` generan la lista una vez. Los diagramas están en `Documentacion/Arquitectura.md`.

## Implementación

Los fragmentos siguientes omiten las comprobaciones de argumentos nulos, que sí están en los métodos. El recorrido secuencial acumula en un solo objeto:

```csharp
foreach (Escenario escenario in escenarios)
{
    acumulador.Agregar(escenario.CalcularResultado());
}
return acumulador.CrearResultado();
```

El recorrido paralelo crea un acumulador por partición y une las partes bajo `lock`:

```csharp
Parallel.For(
    0,
    escenarios.Count,
    opciones,
    () => new AcumuladorResultados(),
    (indice, _, acumuladorLocal) =>
    {
        acumuladorLocal.Agregar(escenarios[indice].CalcularResultado());
        return acumuladorLocal;
    },
    acumuladorLocal =>
    {
        lock (sincronizacion)
        {
            acumuladorGlobal.Combinar(acumuladorLocal);
        }
    });
```

`Combinar` suma cantidades y segundos y se queda con el menor mínimo y el mayor máximo. `ResultadoSimulacion` divide después. `Stopwatch` rodea la llamada a `Ejecutar` y lee `Elapsed.TotalMilliseconds`.

## Aplicación de los contenidos de clase

| Contenido | Aplicación en el proyecto |
| --- | --- |
| Descomposición de datos | Una entrega completa por índice |
| Agrupamiento | Particiones internas de `Parallel.For` |
| Mapeo | Planificación de .NET, con tope en `ParallelOptions` |
| Dependencias | El tiempo de una entrega no lee el de otra |
| Variables compartidas | Lista, acumulador global, objeto de sincronización y opciones |
| Condiciones de carrera | Escrituras locales y `lock` solo en `Combinar` |
| Reducción | `AcumuladorResultados.Combinar` |
| Sincronización | Un `lock` por partición al cerrar |
| Memoria | Lista O(n) y acumuladores locales adicionales |
| Speedup | Razón de medianas en `ResultadoMedicion` |
| Ley de Amdahl | Ejemplo con fracción no medida |
| Localidad de caché | Comentario complementario, sin medición |

## Metodología experimental

Semilla 2026. Tamaños 10000, 100000 y 1000000. Siete configuraciones: secuencial, grados 1, 2, 4, 8, 12 y -1. Cinco repeticiones cronometradas después de un calentamiento validado. El orden de cada ronda rota por posición. La mediana es la medida de comparación. El equipo y el protocolo quedaron en `entorno.csv` el 9 de diciembre de 2026. Esta etapa no repitió esas 105 mediciones.

## Resultados

Los valores completos y las cinco muestras están en `Documentacion/AnalisisDeResultados.md`. La lectura a cuatro decimales de los valores guardados es:

| Entregas | Mediana secuencial | Mejor configuración | Mediana paralela | Speedup | Reducción |
| ---: | ---: | --- | ---: | ---: | ---: |
| 10000 | 0.5314 ms | Grado 2 | 0.4550 ms | 1.1679 | 14.38 % |
| 100000 | 2.6054 ms | Grado -1 | 1.1775 ms | 2.2127 | 54.81 % |
| 1000000 | 22.9734 ms | Grado -1 | 9.7001 ms | 2.3684 | 57.78 % |

La reducción de 10000 usa el valor guardado `14.37711704930372` %. La de 100000 usa `54.805404160589546` %. La de 1000000 usa `57.77682014851959` %.

El grado 1 puede ser más lento que el secuencial. El grado 8 supera al grado 12 en un millón de entregas. La eficiencia nominal del grado 1 con 100000 entregas supera 100 % por la fórmula, no porque se haya medido el uso del procesador. El grado -1 no tiene eficiencia nominal.

Las cuatro demostraciones de consola, de una sola corrida, registraron tiempos paralelos mayores que los secuenciales. No forman parte de las medianas.

## Pruebas y validación

La suite tiene 202 pruebas aprobadas, 0 fallidas y 0 omitidas. 76 se incorporaron en la etapa 8. La cobertura instrumental reportada fue tasa de líneas 0.9110, correspondiente a 1280 de 1405, y tasa de ramas 0.8106, correspondiente a 501 de 618. El cociente 1280/1405 es 0.911032… y el cociente 501/618 es 0.810679…. La diferencia con las tasas reportadas es de redondeo del informe de cobertura. No se sustituye la tasa reportada por ese cociente.

Tres ejecuciones Release consecutivas, sin recompilar entre ellas, aprobaron 202 pruebas. Una ejecución Debug también las aprobó. Las pruebas no demuestran la ausencia absoluta de errores ni de condiciones de carrera.

## Limitaciones

- El modelo es académico.
- No se midió la fracción secuencial dentro de `Ejecutar`, ni los fallos de caché, ni los hilos efectivos, ni el tiempo del `lock` por separado.
- `IReadOnlyList` no hace inmutable la lista.
- El archivo histórico `entorno.csv` repite semilla y repeticiones.
- Faltan los datos de portada y el documento de entrega en Word o PDF.
- Una muestra individual del menú no debe leerse como la mediana oficial.

## Conclusiones

Las dos versiones pueden resumir el mismo conjunto y coincidir en los nueve indicadores. El protocolo de cinco repeticiones muestra una reducción del tiempo mediano al crecer el tamaño, con un speedup aproximado de 2.37 en un millón de entregas para el grado predeterminado de .NET. Ese beneficio no es proporcional al grado máximo. La paralelización añade costos que, en corridas individuales y en el grado 1, pueden hacer más lenta la ejecución paralela.

## Recomendaciones

- Mantener separados el resultado simulado, la corrida individual y la mediana experimental.
- No escribir mediciones nuevas en la carpeta de los CSV históricos.
- Completar la portada con los datos institucionales antes de generar el documento definitivo.
- Si se estudia la fracción de Amdahl del programa, medirla con un experimento diseñado para eso. El ejemplo 0.90 no sirve como esa medición.

## Referencias

### Consultadas en la documentación oficial de Microsoft

Son las páginas de las API usadas por el código. El repositorio no guarda una fecha de consulta. Si una dirección cambia, el nombre del tipo sigue identificando la página.

- `Parallel.For`, sobrecarga con inicialización local, cuerpo y cierre local: https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.for
- `ParallelOptions.MaxDegreeOfParallelism`: https://learn.microsoft.com/dotnet/api/system.threading.tasks.paralleloptions.maxdegreeofparallelism
- Biblioteca de paralelismo de tareas: https://learn.microsoft.com/dotnet/standard/parallel-programming/task-parallel-library-tpl
- Instrucción `lock`: https://learn.microsoft.com/dotnet/csharp/language-reference/statements/lock
- `Stopwatch`: https://learn.microsoft.com/dotnet/api/system.diagnostics.stopwatch
- `Random`: https://learn.microsoft.com/dotnet/api/system.random

### Fuente del modelo

El mandato del proyecto final de Programación Paralela es la fuente de los tramos, las probabilidades, los multiplicadores, los tamaños y los indicadores. Ese enunciado no está archivado como archivo en este repositorio, así que no se le inventa un enlace, un autor ni una fecha.

### Pendientes de verificación

No se agrega una ficha bibliográfica de la ley de Amdahl. La fórmula del informe es el ejemplo hipotético ya usado en el proyecto, con f = 0.90 y p = 4. Una cita de libro o de artículo quedaría pendiente hasta confirmar título, autor y edición.

## Anexos

- `Documentacion/Resultados/mediciones.csv`: 105 mediciones.
- `Documentacion/Resultados/entorno.csv`: equipo y protocolo.
- `Documentacion/AnalisisDeResultados.md`: tablas y lectura.
- `Documentacion/ProgramacionParalela.md`: explicación del diseño paralelo.
- `Documentacion/PlanDePruebas.md`: estrategia y cobertura.
- `Documentacion/CumplimientoDeRequisitos.md`: relación con el mandato.
- `Documentacion/BitacoraDesarrollo.md`: etapas 1 a 9.
