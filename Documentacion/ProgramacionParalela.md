# Programación paralela

Esta explicación usa el código de `SimulacionParalela`, `SimulacionSecuencial` y `AcumuladorResultados`. Describe el diseño. No convierte los tiempos del experimento en una prueba de cada costo teórico.

## 6.1 Descomposición

El conjunto de trabajo es una lista de escenarios ya generados. Cada escenario representa una entrega completa: tres tramos y un tiempo total. La versión paralela no parte un tramo entre trabajadores. Reparte el recorrido por el índice de la entrega.

```csharp
Parallel.For(
    0,
    escenarios.Count,
    opciones,
    () => new AcumuladorResultados(),
    (indice, _, acumuladorLocal) =>
    {
        Escenario escenario = escenarios[indice];
        if (escenario is null)
        {
            throw new ArgumentException("La lista de escenarios no puede contener elementos nulos.", nameof(escenarios));
        }

        acumuladorLocal.Agregar(escenario.CalcularResultado());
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

El intervalo es `[0, escenarios.Count)`. Cada índice se visita una vez. El resultado de la entrega `i` no se usa para calcular la entrega `j`.

## 6.2 Agrupamiento

`Parallel.For` no recibe del programa el tamaño de cada grupo. La biblioteca de tareas agrupa rangos de índices y los entrega a su infraestructura de ejecución. El cuerpo del bucle solo ve un índice y el acumulador local que la propia llamada le pasa.

El programa configura el tope con `ParallelOptions.MaxDegreeOfParallelism`. El agrupamiento concreto, el número de particiones y el momento en que se crean quedan a cargo de `Parallel.For`. Por eso el código no afirma cuántos grupos se formaron en una ejecución.

## 6.3 Mapeo

.NET asigna esas particiones a sus recursos de ejecución mientras el bucle avanza. El mapeo es dinámico: el programa no fija un hilo para un rango de identificadores.

El grado máximo y la cantidad efectiva de hilos son datos distintos.

- Un entero positivo, como 2, 4, 8 o 12, es el máximo de operaciones concurrentes que se le pide a `Parallel.For`.
- El valor -1 conserva el comportamiento predeterminado de .NET.
- El valor 0 y cualquier valor menor que -1 se rechazan antes de entrar al bucle.
- Ninguno de esos números se lee después para contar hilos del sistema operativo. El experimento tampoco registra ese conteo.

En el equipo del 9 de diciembre de 2026, `Environment.ProcessorCount` era 12. El plan incluyó el grado 12 por esa razón. Doce en el plan sigue siendo un tope, no una observación de doce hilos ocupados.

## 6.4 Dependencias

`Escenario.CalcularResultado` usa los tres tramos de ese escenario. No consulta el acumulador ni otra entrega. `Agregar` solo incorpora el `ResultadoEntrega` que acaba de recibir.

La dependencia aparece al final: la mediana, el promedio y los porcentajes del conjunto necesitan los totales. Esa dependencia se resuelve en la reducción, no durante el cálculo de cada entrega.

Que el cálculo de una entrega no use el resultado de otra no demuestra que las muestras generadas sean estadísticamente independientes. El generador avanza con una semilla derivada del identificador; la comparación con la distribución teórica es una comprobación aritmética, no una prueba de independencia.

## 6.5 Variables compartidas

Durante `SimulacionParalela.Ejecutar` se comparten:

| Dato | Uso | Escritura concurrente |
| --- | --- | --- |
| Lista de escenarios | Cada cuerpo lee `escenarios[indice]` | El bucle no agrega, quita ni reemplaza elementos |
| Acumulador global | Recibe cada parte al terminar | Solo dentro del `lock` |
| Objeto `sincronizacion` | Identidad del `lock` de esa ejecución | No se publica fuera del método |
| `ParallelOptions` | Lleva el grado máximo a `Parallel.For` | Se construye antes del bucle y el cuerpo no la modifica |

El acumulador creado en `() => new AcumuladorResultados()` es estado local de la partición. Sus llamadas a `Agregar` no usan el `lock`. El acumulador de `SimulacionSecuencial` también es local al método, porque no hay otro recorrido al mismo tiempo.

`IReadOnlyList<Escenario>` restringe la firma: el método no dispone de `Add` ni del indizador de escritura a través de esa referencia. No congela el objeto original. Si quien llamó conserva una `List<Escenario>` y la modifica durante el recorrido, la interfaz no lo impide. Las llamadas de la aplicación generan la lista y no la modifican mientras `Ejecutar` trabaja.

## 6.6 Prevención de condiciones de carrera

La carrera que el diseño evita es la actualización simultánea del acumulador global.

1. Cada partición actualiza solo su acumulador local.
2. Esas actualizaciones ocurren antes de la reducción.
3. `localFinally` incorpora la parte con `Combinar`.
4. El `lock` rodea únicamente esa llamada. No rodea `CalcularResultado`.
5. El bucle no escribe en la lista de entrada.

```csharp
acumuladorLocal =>
{
    lock (sincronizacion)
    {
        acumuladorGlobal.Combinar(acumuladorLocal);
    }
}
```

El objeto de sincronización se crea en cada `Ejecutar`. Dos llamadas simultáneas no comparten ese `lock` ni su acumulador global. Cada una tiene los suyos.

Este arreglo no demuestra que el programa esté libre de toda condición de carrera. Las pruebas comparan indicadores y, en un caso instrumentado, cuentan lecturas del indizador. Un conteo de lecturas no sustituye una prueba formal de ausencia de carreras.

## 6.7 Reducción

`Combinar` une totales, no promedios:

- suma las cantidades de entregas;
- suma las sumas de segundos, en `long`;
- suma las entregas de hasta 1800 segundos;
- suma las entregas superiores a 2700 segundos;
- conserva el mínimo más pequeño y el máximo más grande.

Un acumulador vacío tiene mínimo y máximo nulos. Al combinarlo, se conserva el extremo que sí exista. El orden de las partes cambia la secuencia de sumas y de comparaciones, no la suma final ni el mínimo o el máximo, porque la suma de enteros es conmutativa y el mínimo y el máximo no dependen del orden.

El promedio es la suma total dividida por la cantidad. Cada porcentaje es un conteo dividido por la cantidad. Si se promediaran los promedios de las particiones, una partición con pocas entregas pesaría igual que una con muchas. Por eso `CrearResultado` se llama una vez, cuando el acumulador global ya recibió todas las partes.

Las entregas intermedias no tienen contador propio. Son las que no son rápidas ni demoradas. Su cantidad es la total menos esos dos conteos, y solo se usa al presentar o al estudiar la distribución.

## 6.8 Complejidad y memoria

Cada entrega se calcula una vez. El trabajo total del recorrido es proporcional a la cantidad de escenarios: O(n). Esa cota describe el trabajo, no el tiempo medido en un equipo.

La lista de escenarios ocupa memoria proporcional a n. El acumulador secuencial añade una cantidad fija de contadores, O(1) además de la lista.

La versión paralela conserva la misma lista y añade los acumuladores locales que cree la infraestructura de `Parallel.For`, más sus estructuras internas de partición y tareas. No se afirma que exista exactamente un acumulador por hilo físico. La cantidad de particiones depende del planificador y del tamaño del recorrido.

Tampoco se afirma una complejidad temporal paralela ideal, como O(n / p), como si fuera una medición. El tiempo observado incluye planificación, sincronización, acceso a memoria y la variabilidad del equipo. Esos tiempos están en los CSV; la cota O(n) no los reemplaza.

## 6.9 Sincronización y caché

Estos costos pueden existir. El experimento no los separó.

| Efecto | Qué puede aportar | Qué se midió |
| --- | --- | --- |
| Planificación | Decidir qué rango ejecuta cada participante | Solo el tiempo completo de `Ejecutar` |
| Creación de tareas | Preparar el trabajo de `Parallel.For` | Incluida, sin una línea propia, en ese tiempo |
| Sincronización | El `lock` de cada `Combinar` | No se cronometró el `lock` aparte |
| Reducción | Sumar las partes y calcular mínimo y máximo | Forma parte de `Ejecutar`, porque ocurre antes de `CrearResultado` y el cronómetro cubre toda la llamada |
| Acceso a memoria | Leer la lista y escribir el acumulador local | Sin contadores de memoria |
| Localidad de caché | Varias particiones pueden leer zonas distintas de la lista o volver a cargar líneas al reducir | No hay medición de fallos de caché. Es un comentario complementario |
| Recolección de basura | Los acumuladores locales son objetos de corta vida | El entorno registró el modo del recolector. No se contaron recolecciones dentro de `Ejecutar` |

El grado 1 puede ser más lento que el recorrido secuencial porque paga la infraestructura de `Parallel.For` y la reducción aunque el tope sea un solo participante. El grado alto puede dejar de mejorar cuando el trabajo extra de coordinar supera el trabajo repartido. Esas son lecturas compatibles con las medianas históricas. No identifican, por sí solas, la causa de cada muestra.

## Ley de Amdahl

La forma usada como ejemplo es:

S(p) = 1 / ((1 - f) + f / p)

f es la fracción del tiempo que se considera paralelizable y p es el grado considerado. Con f = 0.90 y p = 4:

(1 - 0.90) + 0.90 / 4 = 0.10 + 0.225 = 0.325

S(4) = 1 / 0.325 = 40 / 13 ≈ 3.0769

La fracción 0.90 es hipotética. No se midió qué parte de `Ejecutar` quedó en secuencia. No se atribuye al programa una fracción secuencial real. La ley ayuda a recordar que un tope de 4 no produce un speedup de 4 aunque todo el cálculo de entregas sea independiente. No se presenta como la causa demostrada de las medianas del 9 de diciembre de 2026.
