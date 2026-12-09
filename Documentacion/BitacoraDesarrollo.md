# Bitácora de desarrollo

Registro de las tres primeras etapas del simulador de tiempos de entrega. Sirve de base para el informe final.

## Etapa 1. Estructura del proyecto

Commit: `b9042a132656d539eb54e2bd939303cfdbe972e4`  
Mensaje: `configuracion: inicializar estructura del proyecto`

### Funcionalidades implementadas

- Solución de consola en C# con el SDK de .NET 10.
- Carpetas de modelos, servicios, mediciones, informes, pruebas y documentación.
- Punto de entrada en `Program.cs` y una prueba de estructura.

### Decisiones técnicas

- El repositorio Git queda en la carpeta de `SimuladorEntregas.slnx`.
- Los nombres del proyecto están en español. Se mantienen en inglés las palabras y tipos propios de C# y .NET.
- `bin/` y `obj/` quedan fuera del repositorio mediante `.gitignore`.

### Archivos principales

- `SimuladorEntregas.slnx`
- `CodigoFuente/SimuladorEntregas/SimuladorEntregas.csproj`
- `CodigoFuente/SimuladorEntregas/Program.cs`
- `Pruebas/SimuladorEntregas.Pruebas/SimuladorEntregas.Pruebas.csproj`
- `README.md`

### Pruebas realizadas

- `dotnet build` sin errores.
- Prueba del nombre del ensamblado principal.

### Resultados reales

La solución compiló y el primer commit quedó publicado en `main`.

### Observaciones

En esta etapa no existía todavía el modelo ni la simulación.

### Funcionalidades pendientes al cerrar la etapa

- Modelo de tramos y tráfico.
- Generación reproducible.
- Ejecución secuencial y paralela.
- Medición de tiempos e informes.

## Etapa 2. Modelo de simulación

Commit: `fde88043f9d48ff62c728f49268bf85f789da4d2`  
Mensaje: `funcionalidad: implementar modelo de simulacion`

### Funcionalidades implementadas

- Tres tramos por entrega: 8, 12 y 5 minutos.
- Tráfico de 0 a 99: normal hasta 59, moderado de 60 a 89 y congestionado de 90 a 99.
- Cálculo del tiempo en segundos enteros.
- Escenarios generados con una semilla y el identificador de cada simulación.
- Resultado de una entrega con los tres tramos y el total.

### Decisiones técnicas

- El aumento del 50 % se calcula con `(tiempo * 3) / 2`. Los tiempos base oficiales son 480, 720 y 300 segundos, todos pares, así que el resultado es exacto: 720, 1080 y 450 segundos.
- Cada identificador crea su propio `Random`. No hay un generador compartido y el orden de las llamadas no cambia el escenario.
- La mezcla de semilla e identificador es un cálculo fijo. No se usa `HashCode`, porque ese valor cambia entre procesos.
- Los escenarios se crean antes de ejecutarlos, para reutilizar la misma lista en la versión secuencial y en la paralela.

### Archivos principales

- `Modelos/Tramo.cs`
- `Modelos/NivelTrafico.cs`
- `Modelos/Escenario.cs`
- `Modelos/ResultadoEntrega.cs`
- `Servicios/GeneradorEscenarios.cs`
- `Pruebas/PruebaTiemposDeEntrega.cs`
- `Pruebas/PruebaGeneradorEscenarios.cs`

### Pruebas realizadas

Comprobación de los tiempos de tráfico y de la reproducibilidad del generador.

### Resultados reales

| Tráfico | Segundos | Minutos |
| --- | ---: | ---: |
| Normal, moderado y congestionado | 2160 | 36 |
| Normal, normal y normal | 1500 | 25 |
| Congestionado, congestionado y congestionado | 3000 | 50 |
| Normal, normal y congestionado | 1800 | 30 |
| Congestionado, congestionado y normal | 2700 | 45 |
| Moderado, congestionado y congestionado | 2760 | 46 |

Al cerrar la etapa, la compilación no tenía advertencias y las pruebas del modelo pasaban.

### Observaciones

Una entrega de 45 minutos exactos queda disponible como dato. Su clasificación como entrega demorada corresponde a la etapa siguiente: solo cuenta si el tiempo es estrictamente mayor que 2700 segundos.

### Funcionalidades pendientes al cerrar la etapa

- Recorrido secuencial de una lista de escenarios.
- Indicadores del conjunto.
- Ejecución paralela, cronómetro e informes.

## Etapa 3. Simulación secuencial

Commit: `635c3deba4a2b6e0365e968bcf7d00c706cfcf3c`  
Mensaje: `funcionalidad: implementar simulacion secuencial`

### Funcionalidades implementadas

- Recorrido secuencial de escenarios ya generados.
- Cantidad de entregas, suma de segundos, mínimo, máximo y conteos de clasificación.
- Promedio y porcentajes calculados al terminar el recorrido.
- Presentación del promedio y de los porcentajes con dos decimales.
- Caso de cero escenarios, sin mínimo, máximo ni promedio.

### Decisiones técnicas

- `SimulacionSecuencial.Ejecutar` recibe la lista y no genera escenarios.
- El tiempo de cada entrega sale de `Escenario.CalcularResultado`. La simulación no vuelve a calcular el tráfico.
- `AcumuladorResultados` guarda conteos y la suma. No guarda promedios ni porcentajes.
- `ResultadoSimulacion` centraliza el promedio y los porcentajes con división en `double`, después de procesar todos los escenarios.
- Una entrega rápida dura 1800 segundos o menos. Una entrega demorada dura más de 2700 segundos. Los 2700 segundos exactos no se cuentan como demora.
- El acumulador ofrece `Combinar` para que la versión paralela pueda unir resultados parciales sin compartir un generador ni un acumulador entre hilos.
- La suma se almacena en `long`.

### Archivos principales

- `Modelos/AcumuladorResultados.cs`
- `Modelos/ResultadoSimulacion.cs`
- `Servicios/SimulacionSecuencial.cs`
- `Pruebas/PruebaSimulacionSecuencial.cs`

### Pruebas realizadas

- Seis escenarios construidos con el modelo: 25, 30, 36, 45, 46 y 50 minutos.
- Cero escenarios.
- Un solo escenario.
- Treinta minutos exactos.
- Cuarenta y cinco minutos exactos.
- Una entrega de 46 minutos.
- Un millón de entregas de 3000 segundos.
- Escenarios regenerados con la misma semilla.
- Dos ejecuciones de la misma lista.
- Combinación de dos acumuladores parciales frente al recorrido completo.

La compilación de esta etapa terminó con 0 advertencias y 0 errores. La suite completa aprobó 25 pruebas y no falló ninguna. Las pruebas no usan el tiempo de ejecución como criterio de aprobación.

### Resultados reales de la prueba matemática

| Indicador | Resultado |
| --- | ---: |
| Cantidad | 6 |
| Suma total | 13920 segundos |
| Mínimo | 1500 segundos |
| Máximo | 3000 segundos |
| Promedio | 2320.00 segundos |
| Duración del promedio | 38 minutos y 40 segundos |
| Entregas de hasta 30 minutos | 2 |
| Porcentaje de hasta 30 minutos | 33.33% |
| Entregas superiores a 45 minutos | 2 |
| Porcentaje superior a 45 minutos | 33.33% |

La suma interna permanece en `long`. El texto `33.33%` solo aplica dos decimales al mostrar el porcentaje. El valor guardado es el cociente `2 / 6 * 100`.

El millón de entregas de 3000 segundos sumó `3000000000`. Ese número es mayor que el máximo de `int` (`2147483647`).

### Observaciones

Con cero escenarios, el mínimo, el máximo, el promedio y los porcentajes se informan como `No aplicable`.

`GenerarTodos` numera los escenarios desde 1. La simulación secuencial usa el identificador que ya trae cada escenario.

### Funcionalidades pendientes

- Ejecución con `Parallel.For`.
- Medición del tiempo de ejecución.
- Informe por consola de una corrida completa.
- Comparación entre la versión secuencial y la paralela.

## Funcionamiento secuencial

1. El generador, u otra preparación previa, crea la lista de escenarios.
2. `Ejecutar` recorre esa lista con `foreach`, de principio a fin.
3. Cada escenario produce su `ResultadoEntrega` con la suma de los tres tramos.
4. El acumulador suma ese total a un `long`, actualiza el mínimo y el máximo, y clasifica la entrega.
5. Al salir del ciclo, `ResultadoSimulacion` divide la suma y los conteos en `double` para obtener el promedio y los porcentajes.

El ciclo no consulta la semilla ni crea tráfico nuevo. Por eso la misma lista produce siempre los mismos indicadores.

## Importancia de usar long en la suma

Cada entrega aporta un entero de segundos. Un millón de entregas congestionadas aportan 3000 segundos cada una:

`1000000 * 3000 = 3000000000`

El máximo de un `int` es `2147483647`. Si la suma usara `int`, el valor daría la vuelta y dejaría de representar el total. `long` cubre ese resultado y los totales mayores que puede producir el mismo recorrido.

## Etapa 4. Simulación paralela

Esta etapa está implementada en el trabajo local y todavía no tiene commit.

### Funcionalidades implementadas

- Recorrido paralelo de la misma lista de escenarios que usa la versión secuencial.
- Un acumulador local por partición y un acumulador global por cada llamada a `Ejecutar`.
- Reducción de los parciales con `Combinar`, protegida por un `lock`.
- Grado máximo de paralelismo configurable: `-1`, `1`, `2` y otros enteros positivos.
- Rechazo de `0` y de los valores menores que `-1`.

### Descomposición de datos

La lista se divide por entregas. El índice `i` corresponde a `escenarios[i]`, y esa entrega se procesa completa. Los tres tramos no se reparten entre trabajadores: siguen juntos dentro de `Escenario.CalcularResultado`. Una entrega no necesita el resultado de otra.

### Agrupamiento de tareas

`Parallel.For` agrupa índices consecutivos en particiones. El tamaño de cada partición lo decide .NET. El cuerpo de la partición no elige hilos ni reparte el rango a mano.

### Mapeo de tareas a trabajadores

.NET asigna las particiones a trabajadores del grupo de subprocesos. `MaxDegreeOfParallelism` pone un tope de trabajadores que pueden ejecutar particiones al mismo tiempo. Ese tope no es la cantidad de hilos que el proceso termina usando. Con pocas entregas, o con grado `1`, puede trabajar un solo trabajador aunque el equipo tenga más núcleos.

### Variables locales y compartidas

- Local de cada partición: un `AcumuladorResultados` creado en `localInit`. Solo el cuerpo de esa partición llama a `Agregar`.
- Local de cada llamada a `Ejecutar`: el acumulador global y el objeto usado por `lock`. Otra llamada, aunque use la misma instancia de `SimulacionParalela`, tiene los suyos.
- Compartido durante la llamada: el acumulador global, y solo mientras se ejecuta `Combinar`.
- No hay campos de instancia ni variables estáticas que cambien entre llamadas.
- La lista de escenarios se lee y no se modifica.

### Dependencias entre operaciones

Calcular una entrega no depende de las demás. La reducción sí depende de que la partición haya terminado su cuerpo. El promedio y los porcentajes dependen de la suma y de los conteos ya reducidos. Por eso se calculan en `ResultadoSimulacion`, después de que `Parallel.For` regresa. No se promedian resultados parciales.

### Prevención de condiciones de carrera

Cada trabajador escribe solo en su acumulador local. Esas escrituras no necesitan `lock`. La única escritura compartida es `Combinar` sobre el acumulador global, y queda dentro del `lock` de esa ejecución. No se comparte un `Random`: el tráfico ya viene en los escenarios.

### Uso de Parallel.For

Se usa la sobrecarga genérica con `localInit`, cuerpo y `localFinally`, más `ParallelOptions`. El rango es `[0, cantidad)`. `localInit` crea el acumulador de la partición. El cuerpo agrega la entrega de ese índice y devuelve el mismo acumulador. `localFinally` combina ese acumulador con el global.

### Acumuladores locales

`localInit` se ejecuta una vez por partición, no una vez por entrega. El cuerpo reutiliza ese objeto. Un trabajador no recibe el acumulador de otro.

### Reducción de resultados

Al cerrar la partición, `localFinally` suma conteos y el `long` de segundos, y actualiza mínimo y máximo mediante `Combinar`. Cuando todas las particiones han hecho esa unión, `CrearResultado` divide una sola vez para obtener el promedio y los porcentajes.

### Uso y alcance del lock

El `lock` envuelve únicamente `acumuladorGlobal.Combinar(acumuladorLocal)`. No envuelve `CalcularResultado` ni `Agregar`. El objeto de sincronización se crea dentro de `Ejecutar`, así que dos ejecuciones concurrentes no comparten ese cerrojo ni el acumulador global.

### Grado máximo de paralelismo

| Valor | Significado |
| --- | --- |
| `-1` | Sin tope propio: .NET usa su comportamiento predeterminado |
| `1` | Como máximo un trabajador a la vez |
| `2` | Como máximo dos trabajadores a la vez |
| Otro entero positivo | Ese máximo de trabajadores concurrentes |
| `0` o menor que `-1` | Se rechaza antes de iniciar el recorrido |

### Archivos creados y modificados

- Creado: `Servicios/SimulacionParalela.cs`.
- Creado: `Pruebas/PruebaSimulacionParalela.cs`.
- Modificados: `Documentacion/BitacoraDesarrollo.md`, `Documentacion/Arquitectura.md`, `README.md` y el mensaje de `Program.cs`.
- `SimulacionSecuencial` no cambió.

### Pruebas ejecutadas y resultados reales

La prueba matemática usa los mismos seis escenarios de la etapa 3. La versión paralela produjo los mismos indicadores que la secuencial:

| Indicador | Secuencial y paralela |
| --- | ---: |
| Cantidad | 6 |
| Suma total | 13920 segundos |
| Mínimo | 1500 segundos |
| Máximo | 3000 segundos |
| Promedio | 2320 segundos |
| Entregas de hasta 30 minutos | 2 |
| Porcentaje de hasta 30 minutos | 33.33% |
| Entregas superiores a 45 minutos | 2 |
| Porcentaje superior a 45 minutos | 33.33% |

También se comparó la versión paralela con la secuencial en cero escenarios, un escenario, los límites de 30 y 45 minutos, 10000 escenarios, 100000 escenarios y un millón de entregas de 3000 segundos. En el millón, la cantidad fue `1000000` y la suma `3000000000`. Repetir la misma lista dio el mismo resultado. Dos semillas distintas coincidieron cada una con su recorrido secuencial. Los grados `-1`, `1`, `2` y `4` conservaron los indicadores. Los grados `0`, `-2` y `-100` se rechazaron. Dos llamadas concurrentes sobre la misma instancia no mezclaron sus listas. Combinar un acumulador vacío con uno que ya tiene datos no cambia esos datos.

Las pruebas comprueban que la cantidad de entregas del resultado es igual al tamaño de la lista, así que no se pierden ni se duplican entregas. No se usa el tiempo de ejecución como criterio de aprobación.

La compilación terminó con 0 advertencias y 0 errores. La suite completa aprobó 43 pruebas y no falló ninguna. Las 25 pruebas de las etapas anteriores siguen aprobadas.

### Observaciones

Con pocas entregas, el recorrido paralelo puede tardar más que el secuencial por el costo de repartir y reunir. Esta etapa no mide ese tiempo y no afirma una mejora de rendimiento.

El `lock` dura solo la unión de unos pocos enteros. El trabajo de cada entrega queda fuera de esa sección.

### Funcionalidades pendientes

- Medición del tiempo de ejecución con cronómetro.
- Cálculo de la aceleración entre la versión secuencial y la paralela.
- Informe por consola de una corrida completa.
- Esas mediciones son las que podrán decir si la versión paralela resulta más rápida.
