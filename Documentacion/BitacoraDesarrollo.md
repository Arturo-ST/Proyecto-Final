# Bitácora de desarrollo

Registro de las etapas del simulador de tiempos de entrega. Sirve de base para el informe final.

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

Commit: `49f49647782afafacc8b010b63387ab99fbed4e8`  
Mensaje: `funcionalidad: implementar simulacion paralela`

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

La igualdad entre la cantidad de entregas del resultado y el tamaño de la lista, junto con la coincidencia de sumas, mínimos y máximos, es evidencia de equivalencia entre las dos versiones. No demuestra por sí sola que cada posición de la lista se haya procesado exactamente una vez: un índice omitido y otro repetido pueden conservar el mismo total. `IReadOnlyList` solo ofrece una interfaz de lectura; no impide que otra referencia modifique la colección subyacente. Durante la simulación la lista y sus escenarios no deben cambiar. No se usa el tiempo de ejecución como criterio de aprobación.

La compilación terminó con 0 advertencias y 0 errores. La suite completa aprobó 43 pruebas y no falló ninguna. Las 25 pruebas de las etapas anteriores siguen aprobadas.

### Observaciones

Con pocas entregas, el recorrido paralelo puede tardar más que el secuencial por el costo de repartir y reunir. Esta etapa no mide ese tiempo y no afirma una mejora de rendimiento.

El `lock` dura solo la unión de unos pocos enteros. El trabajo de cada entrega queda fuera de esa sección.

### Funcionalidades pendientes

- Medición del tiempo de ejecución con cronómetro.
- Cálculo de la aceleración entre la versión secuencial y la paralela.
- Informe por consola de una corrida completa.
- Esas mediciones son las que podrán decir si la versión paralela resulta más rápida.

## Etapa 5. Validación de resultados

Commit: `8c3a4eb3b81096e5e0df19372240e8f9491975ba`  
Mensaje: `funcionalidad: implementar validacion de resultados`

### Objetivo de la validación

Comprobar, antes de medir el rendimiento, que la simulación secuencial y la paralela producen los mismos indicadores cuando reciben la misma lista. El validador se puede usar después desde el programa principal. No se limita a un verdadero o falso: si hay discrepancias, identifica el indicador y los dos valores.

Medir tiempos sin esta comprobación podría comparar ejecuciones que no calculan lo mismo.

### Indicadores comparados

`ValidadorResultados.Comparar` revisa siempre estos nueve indicadores, aunque ya haya encontrado diferencias:

1. `CantidadEntregas`
2. `SumaTotalSegundos`
3. `TiempoMinimoSegundos`
4. `TiempoMaximoSegundos`
5. `CantidadEntregasHasta30Minutos`
6. `CantidadEntregasSuperioresA45Minutos`
7. `PromedioSegundos`
8. `PorcentajeEntregasHasta30Minutos`
9. `PorcentajeEntregasSuperioresA45Minutos`

No compara `TextoPromedioSegundos` ni los porcentajes ya formateados. Tampoco se detiene en el promedio.

### Igualdad exacta

Los enteros y el `long` se comparan con igualdad exacta. Los `double` anulables también: o los dos son nulos, o los dos tienen el mismo valor. No se usa una tolerancia.

Esa decisión es posible porque las dos simulaciones acumulan segundos enteros y calculan el promedio y los porcentajes una sola vez, al final, con las mismas operaciones. El orden de las particiones no cambia la suma entera, así que no se espera una diferencia de redondeo entre versiones.

### Valores nulos

Un indicador nulo no equivale a cero. En un resultado sin entregas, el mínimo, el máximo, el promedio y los porcentajes son nulos, mientras la suma es cero. Si la otra simulación tiene una entrega de cero segundos, la suma puede coincidir y, aun así, el mínimo nulo queda registrado como distinto del mínimo cero.

`DiferenciaResultado` guarda los valores originales en `object?`, sin pasarlos por el formato de dos decimales. Ese tipo admite el valor tal como sale del indicador, incluido el nulo. El validador solo deposita ahí números y nulos: enteros, `long` y `double`. No usa el contenedor para textos de presentación.

### Detección y registro

`ResultadoValidacion` guarda la cantidad de indicadores comparados y una copia de solo lectura de las diferencias. `Coinciden` es verdadero solo cuando esa colección está vacía. `CantidadDiferencias` es el tamaño de la colección. No hay un segundo campo que pueda contradecir esos datos.

### Integridad del recorrido

Además de los agregados, las pruebas usan `ListaInstrumentadaDeEscenarios`, que existe solo en el proyecto de pruebas. El enumerador cuenta el recorrido secuencial y el indexador cuenta el recorrido paralelo. Cada incremento usa `Interlocked.Increment`. La preparación de la lista y la lectura posterior de los contadores no pasan por esos dos caminos, así que no suman accesos de más.

Con 10000 escenarios, la versión secuencial y la paralela con grados `-1`, `1`, `2` y `4` accedieron a cada índice exactamente una vez. No hubo posiciones omitidas ni repetidas, y el total de accesos fue 10000 en cada ejecución. Cada simulación usó su propia lista instrumentada.

Esta prueba verifica el acceso a cada posición. Junto con la revisión del código y la equivalencia de los indicadores, es evidencia adicional de integridad. No sustituye a esa equivalencia: acceder una vez a un índice no dice, por sí solo, que su tiempo se haya acumulado bien.

### Resultados reales

Semilla fija: `2026`. Para cada tamaño se generó una sola lista y se ejecutaron con ella las dos simulaciones. Los nueve indicadores coincidieron. En los tres casos el validador comparó 9 indicadores, encontró 0 diferencias y el estado de validación fue coincidente.

Los porcentajes y el promedio que se muestran primero son el valor almacenado. Entre paréntesis queda el texto de dos decimales, que no participa en la comparación.

| Indicador | 10000 | 100000 | 1000000 |
| --- | ---: | ---: | ---: |
| Cantidad de entregas | 10000 | 100000 | 1000000 |
| Suma total de segundos | 18799560 | 187614300 | 1875230250 |
| Tiempo mínimo | 1500 | 1500 | 1500 |
| Tiempo máximo | 3000 | 3000 | 3000 |
| Promedio almacenado | 1879.956 | 1876.143 | 1875.23025 |
| Promedio con dos decimales | 1879.96 | 1876.14 | 1875.23 |
| Entregas de hasta 30 minutos | 4642 | 46707 | 467937 |
| Porcentaje almacenado de rápidas | 46.42 | 46.707 | 46.7937 |
| Porcentaje de rápidas con dos decimales | 46.42% | 46.71% | 46.79% |
| Entregas superiores a 45 minutos | 68 | 678 | 7027 |
| Porcentaje almacenado de demoradas | 0.6799999999999999 | 0.6779999999999999 | 0.7027 |
| Porcentaje de demoradas con dos decimales | 0.68% | 0.68% | 0.70% |
| Indicadores comparados | 9 | 9 | 9 |
| Diferencias | 0 | 0 | 0 |
| Validación | coinciden | coinciden | coinciden |

El porcentaje almacenado de entregas demoradas en 10000 y 100000 escenarios es el `double` que queda después de dividir el conteo por el total. Su texto de dos decimales es `0.68%` en ambos tamaños, pero los valores guardados no son idénticos entre sí: `0.6799999999999999` corresponde a 68 de 10000, y `0.6779999999999999` a 678 de 100000.

### Distribución de las entregas

La cantidad intermedia se obtiene restando las entregas rápidas y las demoradas de la cantidad total. No es un indicador que guarde `ResultadoSimulacion`. Su porcentaje usa la misma operación que los otros: `(double)conteo / cantidad * 100.0`. Las filas de porcentaje muestran primero ese `double` y después el texto de dos decimales.

| Categoría | 10000 | 100000 | 1000000 |
| --- | ---: | ---: | ---: |
| Entregas de hasta 30 minutos | 4642 | 46707 | 467937 |
| Porcentaje almacenado de hasta 30 minutos | 46.42 | 46.707 | 46.7937 |
| Texto de hasta 30 minutos | 46.42% | 46.71% | 46.79% |
| Entregas superiores a 30 minutos y hasta 45 minutos | 5290 | 52615 | 525036 |
| Porcentaje calculado de ese intervalo | 52.900000000000006 | 52.615 | 52.50359999999999 |
| Texto de ese intervalo | 52.90% | 52.62% | 52.50% |
| Entregas superiores a 45 minutos | 68 | 678 | 7027 |
| Porcentaje almacenado de superiores a 45 minutos | 0.6799999999999999 | 0.6779999999999999 | 0.7027 |
| Texto de superiores a 45 minutos | 0.68% | 0.68% | 0.70% |

En cada tamaño, las tres cantidades suman el total de entregas.

El promedio de duración de una entrega, expresado en minutos, es el promedio almacenado en segundos dividido entre 60. Describe cuánto dura una entrega. No es el tiempo de ejecución del programa: ese tiempo todavía no se ha medido.

| Duración media de una entrega | 10000 | 100000 | 1000000 |
| --- | ---: | ---: | ---: |
| Promedio almacenado en segundos | 1879.956 | 1876.143 | 1875.23025 |
| Promedio en minutos | 31.3326 | 31.26905 | 31.2538375 |
| Texto de dos decimales en minutos | 31.33 | 31.27 | 31.25 |

### Comparación con el valor esperado teórico

El tiempo base de una entrega son 25 minutos. El tráfico de cada tramo sale de un rango uniforme de 0 a 99: normal con probabilidad 60% y multiplicador 1, moderado con probabilidad 30% y multiplicador 1.5, y congestionado con probabilidad 10% y multiplicador 2.

El valor esperado teórico de la duración es:

E[T] = 25 × (0.60 × 1 + 0.30 × 1.5 + 0.10 × 2)

E[T] = 31.25 minutos.

Con un millón de escenarios y la semilla 2026, el promedio experimental de la duración de una entrega fue 31.2538375 minutos. La diferencia absoluta respecto del valor esperado es 0.0038375 minutos, equivalente a 0.23025 segundos. El error relativo porcentual es 0.01228%.

La cercanía de ambos resultados es evidencia complementaria de consistencia estadística con el modelo probabilístico. Esta comparación no demuestra por sí sola la corrección absoluta del simulador.

Ese promedio es tiempo simulado de entrega. El tiempo computacional de ejecución todavía no se ha medido.

La prueba de los seis escenarios no usa semilla: esos escenarios se construyen a mano. Volvió a dar 6 entregas, 13920 segundos, mínimo 1500, máximo 3000, promedio 2320, 2 rápidas, 2 demoradas y porcentajes cuyo texto es `33.33%`. El validador devolvió coincidencia, 9 indicadores y 0 diferencias.

### Archivos creados y modificados

- Creados: `Modelos/DiferenciaResultado.cs`, `Modelos/ResultadoValidacion.cs`, `Servicios/ValidadorResultados.cs`, `Pruebas/PruebaValidadorResultados.cs` y `Pruebas/ListaInstrumentadaDeEscenarios.cs`.
- Modificados: `Documentacion/BitacoraDesarrollo.md`, `Documentacion/Arquitectura.md` y `README.md`.
- `SimulacionSecuencial` y `SimulacionParalela` no cambiaron. No se añadió instrumentación al código de producción.

### Pruebas ejecutadas

- Resultados iguales y los seis escenarios matemáticos.
- Una diferencia en el mínimo, con el resto de indicadores iguales.
- Varias diferencias a la vez, incluidas las de un porcentaje derivado.
- Promedios cuyo texto de dos decimales coincide y cuyo valor almacenado no.
- Dos resultados vacíos.
- Un resultado vacío frente a una entrega de cero segundos, para separar el nulo del cero.
- Argumentos nulos.
- Colección de diferencias que no se puede modificar desde fuera.
- 10000, 100000 y 1000000 de escenarios con la semilla 2026.
- Semillas 2026 y 7.
- Grados máximos `-1`, `1`, `2` y `4`.
- Integridad del recorrido secuencial y paralelo sobre 10000 posiciones.

### Resultados de compilación

La compilación terminó con 0 advertencias y 0 errores. La suite completa aprobó 66 pruebas y no falló ninguna. Las 43 pruebas anteriores siguen aprobadas. Ninguna prueba usa el tiempo de ejecución como criterio.

### Observaciones

La lista instrumentada cuenta accesos, no demuestra sola la corrección aritmética. Por eso se mantiene junto a la comparación de los nueve indicadores.

`IReadOnlyList` no congela la lista original. Quien llama a `Ejecutar` debe entregar una colección que no se modifique mientras corre la simulación.

### Funcionalidades pendientes

- Medición del tiempo de ejecución con cronómetro.
- Cálculo de la aceleración y de la eficiencia.
- Informe por consola de una corrida completa, reutilizando este validador.
- Esas mediciones quedan para después de haber comprobado que los resultados coinciden.

## Etapa 6. Mediciones de rendimiento

Commit: `b258444fdb980b1d2f908ba54d0d8b9b164f6fff`  
Mensaje: `funcionalidad: implementar mediciones de rendimiento`

### Objetivo

Medir el tiempo computacional de la ejecución secuencial y de la paralela, y compararlos con la mediana de cinco repeticiones. Ese tiempo no es la duración simulada de las entregas. La duración simulada sigue siendo el promedio de segundos de reparto que ya quedó registrado en la etapa 5.

### Intervalo medido

`Stopwatch` arranca inmediatamente antes de `Ejecutar` y se detiene inmediatamente después de recibir `ResultadoSimulacion`. El valor guardado es `Elapsed.TotalMilliseconds`, que conserva fracciones de milisegundo. No se usa `ElapsedMilliseconds` como fuente.

Dentro del intervalo quedan el recorrido, el cálculo de cada entrega, la acumulación, y en la versión paralela el reparto, la sincronización y la reducción, además de la construcción del resultado.

Fuera del intervalo quedan la generación de escenarios, el calentamiento, la validación, la impresión, la escritura de archivos, las estadísticas, la construcción de los servicios y la consulta del entorno.

### Calentamiento

Antes de las rondas, y con la misma lista del tamaño, se ejecuta una vez la versión secuencial y una vez cada configuración paralela. Esos resultados se validan y no entran en las estadísticas. El calentamiento reduce el efecto de la compilación JIT y de la puesta en marcha del paralelismo. No los elimina por completo. No hay esperas artificiales ni un recolector de basura forzado antes de cada ejecución.

### Escenarios, orden y configuraciones

Semilla `2026`. Tamaños `10000`, `100000` y `1000000`, uno cada vez, con una sola lista reutilizada en todas las configuraciones y repeticiones de ese tamaño.

Hay cinco rondas por tamaño. En la ronda `r`, contada desde cero, la primera configuración es la de índice `r` módulo la cantidad de configuraciones, y las demás siguen en orden cíclico. Cada configuración se ejecuta una vez por ronda. No se miden dos configuraciones a la vez. Las cinco mediciones se conservan, también las más lentas. La mediana es la medida principal. El promedio, el mínimo y el máximo se calculan con los mismos valores, sin redondear antes.

`Environment.ProcessorCount` en esta ejecución fue 12. El plan real, sin grados repetidos, fue:

- Secuencial.
- Paralela con grado máximo 1.
- Paralela con grado máximo 2.
- Paralela con grado máximo 4.
- Paralela con grado máximo 8.
- Paralela con grado máximo 12, igual a `Environment.ProcessorCount`.
- Paralela con grado máximo -1, el predeterminado de .NET.

El grado 1 muestra el costo de `Parallel.For` sin concurrencia efectiva entre iteraciones. El grado máximo no es el número real de hilos, trabajadores o núcleos usados.

### Indicadores

Speedup = mediana secuencial / mediana paralela. Mayor que 1: la paralela fue más rápida. Igual a 1: el mismo rendimiento. Menor que 1: la paralela fue más lenta. Si la mediana paralela es cero, el speedup queda como no aplicable.

Eficiencia nominal (%) = speedup / grado máximo × 100. Compara contra el grado configurado, no contra el uso real de la CPU. Puede superar 100. Para el grado -1 queda como no aplicable, porque no hay un grado explícito.

Reducción (%) = (mediana secuencial − mediana paralela) / mediana secuencial × 100. Un valor negativo significa que la paralela tardó más. Si la mediana secuencial es cero, queda como no aplicable.

### Validación

Cada calentamiento y cada repetición medida se comparan, fuera del cronómetro, con el resultado secuencial de referencia de la misma lista, mediante `ValidadorResultados`. También se comprueba que la cantidad de entregas sea la del tamaño. En esta ejecución las 105 mediciones válidas y sus calentamientos coincidieron. No hubo diferencias. La validación del experimento quedó aprobada.

### Entorno de la ejecución

Comando, desde la carpeta del repositorio, después de `dotnet build -c Release` y sin depurador:

```console
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build -- --medir Documentacion/Resultados
```

La captura automática y la obtenida por comandos del sistema quedaron separadas. Fecha de inicio de la captura: `2026-12-09 18:47:07 -04:00`.

| Dato | Valor | Origen |
| --- | --- | --- |
| Modelo del procesador | 12th Gen Intel(R) Core(TM) i5-1235U | Comando del sistema |
| Núcleos físicos | 10 | Comando del sistema |
| Procesadores lógicos según el sistema | 12 | Comando del sistema |
| Procesadores lógicos disponibles para .NET | 12 | Automático |
| Memoria RAM instalada | 16806248448 bytes (15.65203857421875 GiB) | Comando del sistema |
| Sistema operativo | Microsoft Windows 10.0.26300 | Automático |
| Arquitectura del proceso | X64 | Automático |
| Versión del SDK de .NET | 10.0.301 | Comando del sistema |
| Versión del runtime | .NET 10.0.9 | Automático |
| Configuración de compilación | Release | Automático |
| Depurador adjunto | No | Automático |
| Frecuencia de Stopwatch | 10000000 | Automático |
| Modo del recolector de basura | Estación de trabajo, latencia Interactive | Automático |
| Semilla | 2026 | Automático |
| Repeticiones | 5 | Automático |

`Environment.ProcessorCount` es 12. Los núcleos físicos informados por el sistema son 10. No son el mismo dato.

### Resultados de 10000 entregas

Tiempos en milisegundos, sin redondear.

| Configuración | Grado | Medición 1 | Medición 2 | Medición 3 | Medición 4 | Medición 5 | Mediana | Promedio | Mínimo | Máximo | Speedup | Eficiencia nominal | Reducción | Validación |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| Secuencial | No aplicable | 0.45660000000000001 | 0.66749999999999998 | 0.66610000000000003 | 0.53139999999999998 | 0.51670000000000005 | 0.53139999999999998 | 0.56766000000000005 | 0.45660000000000001 | 0.66749999999999998 | Referencia | No aplicable | Referencia | Aprobada |
| Paralela | 1 | 0.50039999999999996 | 0.60729999999999995 | 0.71879999999999999 | 0.72570000000000001 | 0.47510000000000002 | 0.60729999999999995 | 0.60546 | 0.47510000000000002 | 0.72570000000000001 | 0.87502058290795326 | 87.502058290795333 | -14.283025969138119 | Aprobada |
| Paralela | 2 | 0.45500000000000002 | 0.53779999999999994 | 0.57379999999999998 | 0.43390000000000001 | 0.45150000000000001 | 0.45500000000000002 | 0.4904 | 0.43390000000000001 | 0.57379999999999998 | 1.1679120879120879 | 58.395604395604394 | 14.37711704930372 | Aprobada |
| Paralela | 4 | 0.44940000000000002 | 0.41249999999999998 | 0.53359999999999996 | 0.51719999999999999 | 2.0091999999999999 | 0.51719999999999999 | 0.78437999999999997 | 0.41249999999999998 | 2.0091999999999999 | 1.0274555297757153 | 25.686388244392884 | 2.6721866767030469 | Aprobada |
| Paralela | 8 | 0.50090000000000001 | 0.4052 | 0.48549999999999999 | 0.45900000000000002 | 0.49880000000000002 | 0.48549999999999999 | 0.46988000000000002 | 0.4052 | 0.50090000000000001 | 1.094541709577755 | 13.681771369721938 | 8.6375611592021073 | Aprobada |
| Paralela | 12 | 0.48849999999999999 | 5.7927 | 0.47860000000000003 | 0.51139999999999997 | 0.51090000000000002 | 0.51090000000000002 | 1.5564200000000001 | 0.47860000000000003 | 5.7927 | 1.0401252691329026 | 8.6677105761075222 | 3.8577342867896056 | Aprobada |
| Paralela | -1 | 0.50270000000000004 | 0.62960000000000005 | 0.48230000000000001 | 0.48249999999999998 | 0.56669999999999998 | 0.50270000000000004 | 0.53276000000000001 | 0.48230000000000001 | 0.62960000000000005 | 1.0570917047941117 | No aplicable | 5.400828001505448 | Aprobada |

### Resultados de 100000 entregas

| Configuración | Grado | Medición 1 | Medición 2 | Medición 3 | Medición 4 | Medición 5 | Mediana | Promedio | Mínimo | Máximo | Speedup | Eficiencia nominal | Reducción | Validación |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| Secuencial | No aplicable | 3.7027000000000001 | 2.2892999999999999 | 3.6909000000000001 | 2.3342000000000001 | 2.6053999999999999 | 2.6053999999999999 | 2.9244999999999997 | 2.2892999999999999 | 3.7027000000000001 | Referencia | No aplicable | Referencia | Aprobada |
| Paralela | 1 | 2.609 | 2.0367000000000002 | 4.1486000000000001 | 2.3923999999999999 | 2.4761000000000002 | 2.4761000000000002 | 2.7325600000000003 | 2.0367000000000002 | 4.1486000000000001 | 1.0522192157021122 | 105.22192157021122 | 4.9627696323021322 | Aprobada |
| Paralela | 2 | 1.6273 | 2.4035000000000002 | 1.3486 | 2.7061000000000002 | 1.5185999999999999 | 1.6273 | 1.9208199999999997 | 1.3486 | 2.7061000000000002 | 1.6010569655257174 | 80.052848276285872 | 37.54126045904659 | Aprobada |
| Paralela | 4 | 1.1920999999999999 | 1.8567 | 0.85229999999999995 | 1.5179 | 0.96899999999999997 | 1.1920999999999999 | 1.2776000000000001 | 0.85229999999999995 | 1.8567 | 2.1855549031121551 | 54.638872577803873 | 54.245029554003224 | Aprobada |
| Paralela | 8 | 0.97760000000000002 | 1.5749 | 1.0869 | 1.2879 | 1.6621999999999999 | 1.2879 | 1.3179000000000003 | 0.97760000000000002 | 1.6621999999999999 | 2.0229831508657505 | 25.287289385821882 | 50.56805097106011 | Aprobada |
| Paralela | 12 | 1.2727999999999999 | 1.5914999999999999 | 1.2199 | 0.96719999999999995 | 0.93969999999999998 | 1.2199 | 1.1982200000000001 | 0.93969999999999998 | 1.5914999999999999 | 2.135748831871465 | 17.797906932262208 | 53.178014892147075 | Aprobada |
| Paralela | -1 | 1.1775 | 0.94569999999999999 | 1.1656 | 1.5197000000000001 | 1.2796000000000001 | 1.1775 | 1.2176199999999999 | 0.94569999999999999 | 1.5197000000000001 | 2.2126539278131636 | No aplicable | 54.805404160589546 | Aprobada |

### Resultados de 1000000 de entregas

| Configuración | Grado | Medición 1 | Medición 2 | Medición 3 | Medición 4 | Medición 5 | Mediana | Promedio | Mínimo | Máximo | Speedup | Eficiencia nominal | Reducción | Validación |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| Secuencial | No aplicable | 22.302900000000001 | 22.973400000000002 | 23.5654 | 22.848400000000002 | 27.369199999999999 | 22.973400000000002 | 23.811860000000003 | 22.302900000000001 | 27.369199999999999 | Referencia | No aplicable | Referencia | Aprobada |
| Paralela | 1 | 25.222300000000001 | 28.685500000000001 | 23.377600000000001 | 24.671299999999999 | 25.437899999999999 | 25.222300000000001 | 25.478920000000002 | 23.377600000000001 | 28.685500000000001 | 0.91083683882913136 | 91.083683882913135 | -9.7891474487885954 | Aprobada |
| Paralela | 2 | 16.729700000000001 | 17.350899999999999 | 16.313500000000001 | 17.566400000000002 | 13.0566 | 16.729700000000001 | 16.203420000000001 | 13.0566 | 17.566400000000002 | 1.3732105178215988 | 68.660525891079942 | 27.177953633332464 | Aprobada |
| Paralela | 4 | 11.835100000000001 | 25.651299999999999 | 9.5574999999999992 | 11.1066 | 12.984 | 11.835100000000001 | 14.226900000000001 | 9.5574999999999992 | 25.651299999999999 | 1.9411242828535458 | 48.528107071338646 | 48.483463483855246 | Aprobada |
| Paralela | 8 | 11.7746 | 11.9466 | 10.2042 | 10.4566 | 10.6797 | 10.6797 | 11.01234 | 10.2042 | 11.9466 | 2.1511278406696817 | 26.889098008371022 | 53.512758233435186 | Aprobada |
| Paralela | 12 | 11.347 | 11.238200000000001 | 9.5482999999999993 | 11.051500000000001 | 10.8979 | 11.051500000000001 | 10.81658 | 9.5482999999999993 | 11.347 | 2.078758539564765 | 17.322987829706374 | 51.894364787101601 | Aprobada |
| Paralela | -1 | 9.1167999999999996 | 9.1361000000000008 | 10.8629 | 9.7001000000000008 | 10.0442 | 9.7001000000000008 | 9.7720200000000013 | 9.1167999999999996 | 10.8629 | 2.3683673364192122 | No aplicable | 57.77682014851959 | Aprobada |

### Resumen por mediana

| Entregas | Configuración | Mediana (ms) | Speedup | Eficiencia nominal | Reducción (%) | Validación |
| ---: | --- | ---: | ---: | ---: | ---: | --- |
| 10000 | Secuencial | 0.53139999999999998 | Referencia | No aplicable | Referencia | Aprobada |
| 10000 | Grado 1 | 0.60729999999999995 | 0.87502058290795326 | 87.502058290795333 | -14.283025969138119 | Aprobada |
| 10000 | Grado 2 | 0.45500000000000002 | 1.1679120879120879 | 58.395604395604394 | 14.37711704930372 | Aprobada |
| 10000 | Grado 4 | 0.51719999999999999 | 1.0274555297757153 | 25.686388244392884 | 2.6721866767030469 | Aprobada |
| 10000 | Grado 8 | 0.48549999999999999 | 1.094541709577755 | 13.681771369721938 | 8.6375611592021073 | Aprobada |
| 10000 | Grado 12 | 0.51090000000000002 | 1.0401252691329026 | 8.6677105761075222 | 3.8577342867896056 | Aprobada |
| 10000 | Grado -1 | 0.50270000000000004 | 1.0570917047941117 | No aplicable | 5.400828001505448 | Aprobada |
| 100000 | Secuencial | 2.6053999999999999 | Referencia | No aplicable | Referencia | Aprobada |
| 100000 | Grado 1 | 2.4761000000000002 | 1.0522192157021122 | 105.22192157021122 | 4.9627696323021322 | Aprobada |
| 100000 | Grado 2 | 1.6273 | 1.6010569655257174 | 80.052848276285872 | 37.54126045904659 | Aprobada |
| 100000 | Grado 4 | 1.1920999999999999 | 2.1855549031121551 | 54.638872577803873 | 54.245029554003224 | Aprobada |
| 100000 | Grado 8 | 1.2879 | 2.0229831508657505 | 25.287289385821882 | 50.56805097106011 | Aprobada |
| 100000 | Grado 12 | 1.2199 | 2.135748831871465 | 17.797906932262208 | 53.178014892147075 | Aprobada |
| 100000 | Grado -1 | 1.1775 | 2.2126539278131636 | No aplicable | 54.805404160589546 | Aprobada |
| 1000000 | Secuencial | 22.973400000000002 | Referencia | No aplicable | Referencia | Aprobada |
| 1000000 | Grado 1 | 25.222300000000001 | 0.91083683882913136 | 91.083683882913135 | -9.7891474487885954 | Aprobada |
| 1000000 | Grado 2 | 16.729700000000001 | 1.3732105178215988 | 68.660525891079942 | 27.177953633332464 | Aprobada |
| 1000000 | Grado 4 | 11.835100000000001 | 1.9411242828535458 | 48.528107071338646 | 48.483463483855246 | Aprobada |
| 1000000 | Grado 8 | 10.6797 | 2.1511278406696817 | 26.889098008371022 | 53.512758233435186 | Aprobada |
| 1000000 | Grado 12 | 11.051500000000001 | 2.078758539564765 | 17.322987829706374 | 51.894364787101601 | Aprobada |
| 1000000 | Grado -1 | 9.7001000000000008 | 2.3683673364192122 | No aplicable | 57.77682014851959 | Aprobada |

Los archivos con estos valores están en `Documentacion/Resultados/mediciones.csv` y `Documentacion/Resultados/entorno.csv`. El separador es la coma y el decimal es el punto.

### Principales hallazgos experimentales

Estas cifras resumen las medianas ya registradas. Son las mejores medianas observadas en el experimento del 9 de diciembre de 2026, con la semilla 2026 y este equipo. No son una garantía universal de rendimiento.

En 10000 entregas, la mediana secuencial fue 0.53139999999999998 ms, que a cuatro decimales se presenta como 0.5314 ms. La mediana paralela más baja fue la del grado 2: 0.45500000000000002 ms, presentada como 0.4550 ms. El speedup almacenado es 1.1679120879120879, aproximado 1.1679. La reducción almacenada es 14.37711704930372%, aproximada 14.38%.

En 100000 entregas, la mediana secuencial fue 2.6053999999999999 ms, presentada como 2.6054 ms. La mediana paralela más baja fue la del grado -1: 1.1775 ms. El speedup almacenado es 2.2126539278131636, aproximado 2.2127. La reducción almacenada es 54.805404160589546%, aproximada 54.81%.

En 1000000 de entregas, la mediana secuencial fue 22.973400000000002 ms, presentada como 22.9734 ms. La mediana paralela más baja fue la del grado -1: 9.7001000000000008 ms, presentada como 9.7001 ms. El speedup almacenado es 2.3683673364192122, aproximado 2.3684. La reducción almacenada es 57.77682014851959%, aproximada 57.78%. La diferencia entre esas dos medianas almacenadas es 13.273300000000001 ms, que a cuatro decimales se presenta como 13.2733 ms.

Subir el grado máximo no mejoró siempre el tiempo. En un millón de entregas, la mediana del grado 8 fue 10.6797 ms y la del grado 12 fue 11.051500000000001 ms: el grado 8 quedó por debajo del grado 12.

La eficiencia nominal del grado 1 en 100000 entregas fue 105.22192157021122%. Supera 100 porque el speedup de esa fila, 1.0522192157021122, es mayor que el grado configurado. No es una medición de utilización de CPU.

Los tiempos anteriores son lo que se observó. JIT, caché, memoria, planificación, sincronización y recolección de basura pueden influir en una ejecución, pero este experimento no midió esos factores por separado. No se les atribuye la causa de una mediana concreta.

### Ley de Amdahl

S(p) = 1 / ((1 − f) + f / p)

`f` es la fracción paralelizable del modelo, `1 − f` la fracción secuencial y `p` las unidades de procesamiento de ese modelo. La fórmula dice que la parte secuencial no se reduce al aumentar `p`, así que el speedup tiene un techo.

En esta simulación, la preparación del reparto y la construcción del resultado final acompañan a cada llamada. El trabajo por entrega es independiente y es la parte que `Parallel.For` puede repartir. La sincronización y la reducción ocurren al combinar los acumuladores locales, dentro del `lock`. Esas partes, junto con el costo de repartir tareas, limitan cuánto puede mejorar el tiempo al subir el grado máximo.

No hay una medición independiente de `f`. Por eso no se presenta una fracción paralelizable medida. Un ejemplo solo ilustrativo, no obtenido de estas corridas: si `f` fuera 0.90 y `p` fuera 4, S(4) = 1 / (0.10 + 0.90 / 4) = 1 / 0.325 = 40 / 13. Ese número no es un speedup de este experimento.

El grado máximo configurado tampoco es `p` medido: no indica cuántas unidades llegó a usar el proceso.

### Archivos

- Creados: `Mediciones/ConfiguracionMedicion.cs`, `Mediciones/EstadisticasMedicion.cs`, `Mediciones/ResultadoMedicion.cs`, `Mediciones/FalloValidacion.cs`, `Mediciones/ResultadoExperimento.cs`, `Mediciones/InformacionEntorno.cs`, `Mediciones/MedidorRendimiento.cs`, `Mediciones/EscritorResultadosCsv.cs`, `Pruebas/PruebaMedicionesRendimiento.cs`, `Documentacion/Resultados/mediciones.csv` y `Documentacion/Resultados/entorno.csv`.
- Eliminado: `Mediciones/CapaMediciones.cs`, sustituido por esas clases.
- Modificados: `Program.cs`, `Documentacion/BitacoraDesarrollo.md`, `Documentacion/Arquitectura.md` y `README.md`.
- `SimulacionSecuencial` y `SimulacionParalela` no cambiaron.

`Program.cs` solo reconoce `--medir` para lanzar el experimento y escribir los CSV. No hay menú ni informe final por consola.

### Pruebas y compilación

La compilación en Debug y en Release terminó con 0 advertencias y 0 errores. La suite aprobó 91 pruebas, con 0 fallidas y 0 omitidas. Las 66 pruebas anteriores siguen aprobadas. Ninguna prueba exige que la versión paralela sea más rápida ni usa un límite de milisegundos como criterio.

### Observaciones

En 10000 y en 1000000 de entregas, el grado 1 tuvo speedup menor que 1: la paralela tardó más que la secuencial. En 100000 el grado 1 quedó apenas por encima de 1. El speedup no se supone mayor que 1.

La eficiencia nominal del grado 1 en 100000 entregas supera 100. El cálculo no la recorta. Sigue siendo una comparación contra el grado configurado, no una medición de CPU.

Algunas repeticiones se alejaron del resto, por ejemplo 5.7927 ms en el grado 12 de 10000 entregas y 25.651299999999999 ms en el grado 4 del millón. Permanecen en la serie. La mediana evita que una sola de ellas defina la comparación.

La mediana más baja del millón de entregas fue la del grado -1: 9.7001000000000008 ms, con speedup 2.3683673364192122. Esa configuración no tiene eficiencia nominal.

### Limitaciones experimentales

El experimento se hizo en un solo equipo, con cinco repeticiones por configuración y una sola semilla, la 2026. Otros procesos del sistema operativo pudieron influir. También pudieron influir la frecuencia dinámica y la temperatura del procesador, la compilación JIT y la recolección de basura. No hay mediciones directas de utilización de CPU ni de fallos de caché. El grado máximo configurado no es el número de trabajadores que llegó a usar el proceso. No hay una medición independiente de la fracción paralelizable de la ley de Amdahl.

El cronómetro cubre solo la ejecución de los algoritmos. No incluye la generación de los escenarios ni el resto del procesamiento del programa.

El identificador del sistema operativo se conserva tal como lo entregó el runtime: `Microsoft Windows 10.0.26300`. No se le asigna otro nombre.

### Funcionalidades pendientes

- Informe final por consola, con menú y presentación de una corrida, reutilizando el validador y estas mediciones.

## Etapa 7. Presentación de resultados e interfaz de consola

Commit: `a27af5e392c7e888dc0777da776969bb6754f3e7`

Mensaje: `funcionalidad: implementar presentacion de resultados`

### Objetivo

Ofrecer una consola en español para ejecutar simulaciones, comparar los algoritmos, ver los indicadores de las entregas, consultar el modelo y lanzar el experimento de rendimiento. La interfaz reutiliza el generador, las dos simulaciones, el validador y las fórmulas de `ResultadoMedicion`. No agrega dependencias.

### Diseño del menú

El menú ofrece siete opciones:

1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.

Después de cada operación vuelve a mostrarse. El regreso es un ciclo, no una llamada recursiva. Una opción desconocida informa el error y sigue. Si `ReadLine` devuelve nulo, porque se cerró la entrada, el programa se despide y termina. No usa `Console.Clear` ni `Console.ReadKey`, así que también funciona con la entrada o la salida redirigidas. La entrada y la salida de la consola se leen como UTF-8.

### Arquitectura de presentación

`Program.cs` distingue el menú del argumento `--medir`. El resto está en `Informes`:

- `MenuConsola` lee la entrada y coordina las opciones.
- `EjecutorDeSimulacion` genera una lista y ejecuta las dos simulaciones.
- `FormateadorResultados` prepara el texto.
- `InformeSimulacion`, `InformeRendimiento` e `InformeModelo` escriben cada vista.
- `ProtectorDeResultados` y `AplicacionDeMedicion` deciden la carpeta y guardan el experimento.
- `ParametrosDeConsola` reúne la semilla 2026, el grado -1, el tope de la interfaz y los tres tamaños oficiales.

Se eliminó `CapaInformes`, que solo reservaba la carpeta. `SimulacionSecuencial` y `SimulacionParalela` no cambiaron.

### Flujo de ejecución

En las opciones 1 a 4 el programa pide la semilla y el grado. Enter deja 2026 y -1. Genera una sola lista y esa misma lista entra en `SimulacionSecuencial.Ejecutar` y en `SimulacionParalela.Ejecutar`. El cronómetro arranca inmediatamente antes de cada `Ejecutar` y se detiene al recibir el resultado. La generación, `ValidadorResultados.Comparar` y el texto quedan fuera. El speedup, la eficiencia nominal y la reducción de esa corrida salen de `ResultadoMedicion.CalcularSpeedup`, `CalcularEficienciaNominal` y `CalcularReduccionPorcentual`, aplicados a esos dos tiempos individuales.

Esos tiempos se presentan como medición individual de demostración. No son la mediana ni el resultado oficial de las cinco repeticiones de la etapa 6. Si la validación no queda aprobada, o si la cantidad no es la pedida, el informe no publica speedup, eficiencia, reducción ni diferencia absoluta.

La opción 5 pide confirmación, llama a `MedidorRendimiento` con 10000, 100000 y 1000000 entregas, y conserva calentamiento, cinco repeticiones, validación y rotación del orden. Después muestra la tabla por tamaño, señala la menor mediana paralela y avisa si la secuencial fue más rápida que todas las paralelas. También lista el entorno capturado.

La opción 6 describe los tiempos base, el tráfico, la suma de los tres tramos, la clasificación y las dos implementaciones. Los minutos, los porcentajes 60/30/10 y los límites de 30 y 45 minutos salen de las constantes del código.

### Validaciones de entradas

La cantidad personalizada acepta enteros de 1 a 1000000. Rechaza la línea vacía, el texto que no es un entero, los negativos, el cero y lo que supere el millón, y vuelve a preguntar. El millón es un límite de seguridad de la interfaz. `GeneradorEscenarios` no lo impone.

La semilla vacía vale 2026. Si el texto no es un entero, se rechaza. Cualquier `int` válido, incluido el cero o un negativo, se acepta, porque el generador también lo acepta.

El grado se elige en una lista armada con `ConfiguracionMedicion.CrearPlan`, sin la fila secuencial y sin repetir 1, 2, 4, 8 ni `Environment.ProcessorCount`. En este equipo la lista es 1, 2, 4, 8, 12 y -1. Enter selecciona -1. El texto del menú aclara que el grado máximo no es la cantidad efectiva de hilos.

### Formato de indicadores

La tabla usa nombres comprensibles para los nueve indicadores. Los porcentajes se muestran con dos decimales mediante el texto que ya calcula `ResultadoSimulacion`; la comparación usa los `double` guardados, antes de ese formato. Un indicador nulo se ve como "No aplicable" en la tabla. En la lista de diferencias, el mismo nulo se escribe "nulo" y no se cambia por cero ni por "No aplicable". Los `double` de una diferencia se muestran con `G17`.

El tiempo de una entrega aparece en segundos y también en minutos y segundos. El tiempo acumulado conserva los segundos originales y un desglose en horas que puede pasar de 24. No usa el formato `hh:mm:ss` de `TimeSpan`. El promedio en minutos y segundos es el que ya define el modelo a partir de los segundos enteros; al lado sigue el promedio con dos decimales.

Las barras usan `#` y `.`. Su escala es el mayor de los dos tiempos de esa ejecución, así que la barra más larga es la ejecución más lenta, sea la secuencial o la paralela.

### Diferencia entre resultados operativos y computacionales

Los indicadores de entregas describen la duración simulada del reparto: suma, mínimo, máximo, promedio y porcentajes. El tiempo acumulado es la suma de esas duraciones, no una jornada real ni el tiempo que tardó el programa. El tiempo computacional es lo que midió `Stopwatch` alrededor de `Ejecutar`, en milisegundos. Una corrida del menú publica ese par de tiempos como demostración. El experimento de la opción 5 y de `--medir` publica medianas de cinco repeticiones.

### Ejemplos reales de ejecución

Se usó la compilación Release, sin depurador, ejecutando el ensamblado y redirigiendo la entrada. Las respuestas no aparecen en la salida porque el programa no las repite. En las tres cantidades oficiales la entrada fue la opción, una línea vacía para la semilla 2026, una línea vacía para el grado -1 y después 0 para salir. Secuencial y paralela coincidieron en los nueve indicadores.

| Indicador | 10000 | 100000 | 1000000 |
| --- | ---: | ---: | ---: |
| Cantidad de entregas | 10000 | 100000 | 1000000 |
| Suma total de segundos | 18799560 | 187614300 | 1875230250 |
| Tiempo mínimo | 1500 s, 25 min | 1500 s, 25 min | 1500 s, 25 min |
| Tiempo máximo | 3000 s, 50 min | 3000 s, 50 min | 3000 s, 50 min |
| Entregas de hasta 30 minutos | 4642 | 46707 | 467937 |
| Entregas superiores a 45 minutos | 68 | 678 | 7027 |
| Promedio mostrado | 1879.96 s | 1876.14 s | 1875.23 s |
| Porcentaje de hasta 30 minutos | 46.42% | 46.71% | 46.79% |
| Porcentaje de más de 45 minutos | 0.68% | 0.68% | 0.70% |

Estos agregados son los mismos de la etapa 5. La validación de cada demostración quedó aprobada, con 9 indicadores y 0 diferencias.

Los tiempos computacionales de estas cuatro corridas son mediciones individuales, con grado -1. La eficiencia nominal quedó "No aplicable". En las cuatro, la ejecución paralela tardó más que la secuencial. Eso no sustituye las medianas del 9 de diciembre de 2026 ni se presenta como el resultado de cinco repeticiones.

| Entregas | Secuencial | Paralela | Speedup | Reducción |
| ---: | ---: | ---: | ---: | ---: |
| 10000 | 4.0028 ms | 21.3128 ms | 0.1878 | -432.4473 % |
| 100000 | 11.6501 ms | 17.8482 ms | 0.6527 | -53.2021 % |
| 1000000 | 49.4925 ms | 123.2885 ms | 0.4014 | -149.1054 % |
| 50, personalizada | 1.0378 ms | 14.0625 ms | 0.0738 | -1255.0299 % |

Salida de 10000 entregas:

```text
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Simulación de 10000 entregas.
Semilla (Enter para usar 2026):
Grado máximo de paralelismo.
El grado máximo no representa necesariamente la cantidad efectiva de hilos.
Enter para usar -1, la configuración predeterminada de .NET.
1. Paralela, grado máximo 1
2. Paralela, grado máximo 2
3. Paralela, grado máximo 4
4. Paralela, grado máximo 8
5. Paralela, grado máximo 12 (igual a Environment.ProcessorCount)
6. Paralela, grado máximo -1 (predeterminado de .NET)
Seleccione un grado:
Generando una sola lista de escenarios. La validación y este informe quedan fuera del cronómetro.
Informe operativo de las entregas
----------------------------------
Cantidad solicitada: 10000
Semilla: 2026
Grado máximo configurado: -1
El grado máximo limita el paralelismo. No representa la cantidad efectiva de hilos.
Las dos simulaciones recorrieron la misma lista de escenarios.

Indicador                                      | Secuencial                                             | Paralela                                              
----------------------------------------------------------------------------------------------------------------------------------------------------------------
Cantidad de entregas                           | 10000                                                  | 10000                                                 
Suma total de segundos                         | 18799560 segundos (5222 horas, 6 minutos y 0 segundos) | 18799560 segundos (5222 horas, 6 minutos y 0 segundos)
Tiempo mínimo                                  | 1500 segundos (25 minutos y 0 segundos)                | 1500 segundos (25 minutos y 0 segundos)               
Tiempo máximo                                  | 3000 segundos (50 minutos y 0 segundos)                | 3000 segundos (50 minutos y 0 segundos)               
Entregas de hasta 30 minutos                   | 4642                                                   | 4642                                                  
Entregas superiores a 45 minutos               | 68                                                     | 68                                                    
Promedio                                       | 1879.96 segundos (31 minutos y 19 segundos)            | 1879.96 segundos (31 minutos y 19 segundos)           
Porcentaje de entregas de hasta 30 minutos     | 46.42%                                                 | 46.42%                                                
Porcentaje de entregas superiores a 45 minutos | 0.68%                                                  | 0.68%

El tiempo acumulado es la suma de las duraciones simuladas de las entregas.
No es la duración de una jornada real de reparto ni el tiempo computacional de esta ejecución.
Los porcentajes se muestran con dos decimales. La validación comparó los valores originales, sin ese formato.

Validación
Estado: Aprobada
Indicadores comparados: 9
Diferencias: 0
Cantidad de entregas esperada: 10000
La cantidad secuencial coincide con la esperada: sí
La cantidad paralela coincide con la esperada: sí
Los resultados coinciden. Validación aprobada.

Rendimiento computacional de esta demostración
Medición individual de demostración. No es la mediana del experimento oficial de cinco repeticiones.
Tiempo computacional secuencial: 4.0028 ms
Tiempo computacional paralelo: 21.3128 ms
Grado máximo configurado: -1
Speedup: 0.1878
Eficiencia nominal: No aplicable
Reducción porcentual: -432.4473 %
Diferencia absoluta: 17.3100 ms
Las barras comparan los dos tiempos de esta ejecución. La más larga es el mayor tiempo.
Secuencial [######..........................] 4.0028 ms
Paralela   [################################] 21.3128 ms
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Hasta luego.
```

Salida de 100000 entregas:

```text
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Simulación de 100000 entregas.
Semilla (Enter para usar 2026):
Grado máximo de paralelismo.
El grado máximo no representa necesariamente la cantidad efectiva de hilos.
Enter para usar -1, la configuración predeterminada de .NET.
1. Paralela, grado máximo 1
2. Paralela, grado máximo 2
3. Paralela, grado máximo 4
4. Paralela, grado máximo 8
5. Paralela, grado máximo 12 (igual a Environment.ProcessorCount)
6. Paralela, grado máximo -1 (predeterminado de .NET)
Seleccione un grado:
Generando una sola lista de escenarios. La validación y este informe quedan fuera del cronómetro.
Informe operativo de las entregas
----------------------------------
Cantidad solicitada: 100000
Semilla: 2026
Grado máximo configurado: -1
El grado máximo limita el paralelismo. No representa la cantidad efectiva de hilos.
Las dos simulaciones recorrieron la misma lista de escenarios.

Indicador                                      | Secuencial                                               | Paralela                                                
--------------------------------------------------------------------------------------------------------------------------------------------------------------------
Cantidad de entregas                           | 100000                                                   | 100000                                                  
Suma total de segundos                         | 187614300 segundos (52115 horas, 5 minutos y 0 segundos) | 187614300 segundos (52115 horas, 5 minutos y 0 segundos)
Tiempo mínimo                                  | 1500 segundos (25 minutos y 0 segundos)                  | 1500 segundos (25 minutos y 0 segundos)                 
Tiempo máximo                                  | 3000 segundos (50 minutos y 0 segundos)                  | 3000 segundos (50 minutos y 0 segundos)                 
Entregas de hasta 30 minutos                   | 46707                                                    | 46707                                                   
Entregas superiores a 45 minutos               | 678                                                      | 678                                                     
Promedio                                       | 1876.14 segundos (31 minutos y 16 segundos)              | 1876.14 segundos (31 minutos y 16 segundos)             
Porcentaje de entregas de hasta 30 minutos     | 46.71%                                                   | 46.71%                                                  
Porcentaje de entregas superiores a 45 minutos | 0.68%                                                    | 0.68%

El tiempo acumulado es la suma de las duraciones simuladas de las entregas.
No es la duración de una jornada real de reparto ni el tiempo computacional de esta ejecución.
Los porcentajes se muestran con dos decimales. La validación comparó los valores originales, sin ese formato.

Validación
Estado: Aprobada
Indicadores comparados: 9
Diferencias: 0
Cantidad de entregas esperada: 100000
La cantidad secuencial coincide con la esperada: sí
La cantidad paralela coincide con la esperada: sí
Los resultados coinciden. Validación aprobada.

Rendimiento computacional de esta demostración
Medición individual de demostración. No es la mediana del experimento oficial de cinco repeticiones.
Tiempo computacional secuencial: 11.6501 ms
Tiempo computacional paralelo: 17.8482 ms
Grado máximo configurado: -1
Speedup: 0.6527
Eficiencia nominal: No aplicable
Reducción porcentual: -53.2021 %
Diferencia absoluta: 6.1981 ms
Las barras comparan los dos tiempos de esta ejecución. La más larga es el mayor tiempo.
Secuencial [#####################...........] 11.6501 ms
Paralela   [################################] 17.8482 ms
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Hasta luego.
```

Salida de 1000000 de entregas:

```text
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Simulación de 1000000 entregas.
Semilla (Enter para usar 2026):
Grado máximo de paralelismo.
El grado máximo no representa necesariamente la cantidad efectiva de hilos.
Enter para usar -1, la configuración predeterminada de .NET.
1. Paralela, grado máximo 1
2. Paralela, grado máximo 2
3. Paralela, grado máximo 4
4. Paralela, grado máximo 8
5. Paralela, grado máximo 12 (igual a Environment.ProcessorCount)
6. Paralela, grado máximo -1 (predeterminado de .NET)
Seleccione un grado:
Generando una sola lista de escenarios. La validación y este informe quedan fuera del cronómetro.
Informe operativo de las entregas
----------------------------------
Cantidad solicitada: 1000000
Semilla: 2026
Grado máximo configurado: -1
El grado máximo limita el paralelismo. No representa la cantidad efectiva de hilos.
Las dos simulaciones recorrieron la misma lista de escenarios.

Indicador                                      | Secuencial                                                   | Paralela                                                    
----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Cantidad de entregas                           | 1000000                                                      | 1000000                                                     
Suma total de segundos                         | 1875230250 segundos (520897 horas, 17 minutos y 30 segundos) | 1875230250 segundos (520897 horas, 17 minutos y 30 segundos)
Tiempo mínimo                                  | 1500 segundos (25 minutos y 0 segundos)                      | 1500 segundos (25 minutos y 0 segundos)                     
Tiempo máximo                                  | 3000 segundos (50 minutos y 0 segundos)                      | 3000 segundos (50 minutos y 0 segundos)                     
Entregas de hasta 30 minutos                   | 467937                                                       | 467937                                                      
Entregas superiores a 45 minutos               | 7027                                                         | 7027                                                        
Promedio                                       | 1875.23 segundos (31 minutos y 15 segundos)                  | 1875.23 segundos (31 minutos y 15 segundos)                 
Porcentaje de entregas de hasta 30 minutos     | 46.79%                                                       | 46.79%                                                      
Porcentaje de entregas superiores a 45 minutos | 0.70%                                                        | 0.70%

El tiempo acumulado es la suma de las duraciones simuladas de las entregas.
No es la duración de una jornada real de reparto ni el tiempo computacional de esta ejecución.
Los porcentajes se muestran con dos decimales. La validación comparó los valores originales, sin ese formato.

Validación
Estado: Aprobada
Indicadores comparados: 9
Diferencias: 0
Cantidad de entregas esperada: 1000000
La cantidad secuencial coincide con la esperada: sí
La cantidad paralela coincide con la esperada: sí
Los resultados coinciden. Validación aprobada.

Rendimiento computacional de esta demostración
Medición individual de demostración. No es la mediana del experimento oficial de cinco repeticiones.
Tiempo computacional secuencial: 49.4925 ms
Tiempo computacional paralelo: 123.2885 ms
Grado máximo configurado: -1
Speedup: 0.4014
Eficiencia nominal: No aplicable
Reducción porcentual: -149.1054 %
Diferencia absoluta: 73.7960 ms
Las barras comparan los dos tiempos de esta ejecución. La más larga es el mayor tiempo.
Secuencial [#############...................] 49.4925 ms
Paralela   [################################] 123.2885 ms
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Hasta luego.
```

La sesión siguiente escribió `xyz`, luego la opción 4, una cantidad vacía, `abc`, `-5`, `0`, `1000001` y por último `50`. La semilla escrita fue `2026` y el grado, Enter. Después eligió 6, canceló el experimento con `n` y salió con 0. La simulación de 50 entregas también quedó validada. Su suma fue 95280 segundos, el mínimo 1500, el máximo 2520, 22 entregas de hasta 30 minutos, ninguna superior a 45, promedio 1905.60 segundos, 44.00% y 0.00%.

```text
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Opción no reconocida. Escriba un número del menú.
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Cantidad de entregas, entre 1 y 1000000. Este máximo es un límite de seguridad de la interfaz, no una limitación matemática del simulador:
La cantidad no puede estar vacía.
Cantidad de entregas, entre 1 y 1000000. Este máximo es un límite de seguridad de la interfaz, no una limitación matemática del simulador:
La cantidad contiene caracteres que no forman un número entero.
Cantidad de entregas, entre 1 y 1000000. Este máximo es un límite de seguridad de la interfaz, no una limitación matemática del simulador:
La cantidad no puede ser negativa.
Cantidad de entregas, entre 1 y 1000000. Este máximo es un límite de seguridad de la interfaz, no una limitación matemática del simulador:
La cantidad no puede ser cero.
Cantidad de entregas, entre 1 y 1000000. Este máximo es un límite de seguridad de la interfaz, no una limitación matemática del simulador:
La cantidad supera el límite de la interfaz, que es 1000000.
Cantidad de entregas, entre 1 y 1000000. Este máximo es un límite de seguridad de la interfaz, no una limitación matemática del simulador:
Semilla (Enter para usar 2026):
Grado máximo de paralelismo.
El grado máximo no representa necesariamente la cantidad efectiva de hilos.
Enter para usar -1, la configuración predeterminada de .NET.
1. Paralela, grado máximo 1
2. Paralela, grado máximo 2
3. Paralela, grado máximo 4
4. Paralela, grado máximo 8
5. Paralela, grado máximo 12 (igual a Environment.ProcessorCount)
6. Paralela, grado máximo -1 (predeterminado de .NET)
Seleccione un grado:
Generando una sola lista de escenarios. La validación y este informe quedan fuera del cronómetro.
Informe operativo de las entregas
----------------------------------
Cantidad solicitada: 50
Semilla: 2026
Grado máximo configurado: -1
El grado máximo limita el paralelismo. No representa la cantidad efectiva de hilos.
Las dos simulaciones recorrieron la misma lista de escenarios.

Indicador                                      | Secuencial                                         | Paralela                                          
--------------------------------------------------------------------------------------------------------------------------------------------------------
Cantidad de entregas                           | 50                                                 | 50                                                
Suma total de segundos                         | 95280 segundos (26 horas, 28 minutos y 0 segundos) | 95280 segundos (26 horas, 28 minutos y 0 segundos)
Tiempo mínimo                                  | 1500 segundos (25 minutos y 0 segundos)            | 1500 segundos (25 minutos y 0 segundos)           
Tiempo máximo                                  | 2520 segundos (42 minutos y 0 segundos)            | 2520 segundos (42 minutos y 0 segundos)           
Entregas de hasta 30 minutos                   | 22                                                 | 22                                                
Entregas superiores a 45 minutos               | 0                                                  | 0                                                 
Promedio                                       | 1905.60 segundos (31 minutos y 45 segundos)        | 1905.60 segundos (31 minutos y 45 segundos)       
Porcentaje de entregas de hasta 30 minutos     | 44.00%                                             | 44.00%                                            
Porcentaje de entregas superiores a 45 minutos | 0.00%                                              | 0.00%

El tiempo acumulado es la suma de las duraciones simuladas de las entregas.
No es la duración de una jornada real de reparto ni el tiempo computacional de esta ejecución.
Los porcentajes se muestran con dos decimales. La validación comparó los valores originales, sin ese formato.

Validación
Estado: Aprobada
Indicadores comparados: 9
Diferencias: 0
Cantidad de entregas esperada: 50
La cantidad secuencial coincide con la esperada: sí
La cantidad paralela coincide con la esperada: sí
Los resultados coinciden. Validación aprobada.

Rendimiento computacional de esta demostración
Medición individual de demostración. No es la mediana del experimento oficial de cinco repeticiones.
Tiempo computacional secuencial: 1.0378 ms
Tiempo computacional paralelo: 14.0625 ms
Grado máximo configurado: -1
Speedup: 0.0738
Eficiencia nominal: No aplicable
Reducción porcentual: -1255.0299 %
Diferencia absoluta: 13.0247 ms
Las barras comparan los dos tiempos de esta ejecución. La más larga es el mayor tiempo.
Secuencial [##..............................] 1.0378 ms
Paralela   [################################] 14.0625 ms
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Información del modelo
----------------------
Tiempos base
Tramo 1, del centro a la avenida: 8 minutos.
Tramo 2, de la avenida a la zona: 12 minutos.
Tramo 3, de la zona al destino: 5 minutos.

Condiciones de tráfico
Normal, valores 0 a 59: 60%, multiplicador 1. El tiempo base se mantiene.
Moderado, valores 60 a 89: 30%, multiplicador 1.5. El aumento del 50 % usa segundos enteros, (tiempo * 3) / 2.
Congestionado, valores 90 a 99: 10%, multiplicador 2. El tiempo base se duplica.

Modelo matemático
Tiempo total de entrega = suma de los tiempos ajustados de los tres tramos.

Clasificación
Entrega rápida: hasta 30 minutos inclusive (1800 segundos).
Entrega demorada: superior a 45 minutos (2700 segundos). Un tiempo de exactamente 45 minutos no es demorado.

Implementaciones
Secuencial: recorrido mediante foreach.
Paralela: Parallel.For, acumuladores locales y reducción sincronizada mediante lock.

La descomposición es por entrega completa, no por tramo.
Cada entrega se calcula con sus propios datos y no depende del resultado de otra.
Cada trabajador acumula en su propio objeto. El acumulador compartido solo se actualiza dentro del lock, al combinar una partición.
La reducción suma conteos y segundos, y conserva el mínimo y el máximo. No promedia promedios parciales.
La duración simulada es el tiempo de reparto de las entregas. El tiempo computacional es lo que tarda el programa en ejecutar el algoritmo.
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
El experimento mide 10000, 100000 y 1000000 entregas.
Usa cinco repeticiones, calentamiento, validación y rotación del orden.
Los CSV se guardan en una carpeta nueva. Los resultados históricos de Documentacion/Resultados no se modifican.
Escriba S para iniciar el experimento, u otra línea para volver al menú:
Experimento cancelado. Se vuelve al menú.
Simulador de tiempos de entrega
================================
1. Ejecutar simulación de 10,000 entregas.
2. Ejecutar simulación de 100,000 entregas.
3. Ejecutar simulación de 1,000,000 de entregas.
4. Ejecutar simulación personalizada.
5. Ejecutar experimento de rendimiento.
6. Consultar información del modelo.
0. Salir.
Seleccione una opción:
Hasta luego.
```

No se ejecutó un experimento completo de cinco repeticiones. La opción 5 solo se usó para mostrar la cancelación y el regreso al menú.

### Comparación entre mediciones individuales y experimentales

Las cuatro corridas del menú fueron una sola ejecución, con grado -1 y sin entrar en las cinco repeticiones ni en la mediana. Sirven para demostrar la interfaz. No sustituyen el experimento controlado de la etapa 6.

| Entregas | Secuencial individual (ms) | Paralela individual (ms) | Speedup | Reducción |
| --- | ---: | ---: | ---: | ---: |
| 10000 | 4.0028 | 21.3128 | 0.1878 | -432.4473% |
| 100000 | 11.6501 | 17.8482 | 0.6527 | -53.2021% |
| 1000000 | 49.4925 | 123.2885 | 0.4014 | -149.1054% |
| 50 | 1.0378 | 14.0625 | 0.0738 | -1255.0299% |

En el experimento del 9 de diciembre de 2026, con calentamiento fuera de la estadística y cinco repeticiones, las medianas fueron otras. Para 10000 entregas, la mediana secuencial fue 0.53139999999999998 ms y la menor mediana paralela observada fue la del grado 2, 0.45500000000000002 ms, con speedup 1.1679120879120879 y reducción 14.37711704930372%. Para 100000, la mediana secuencial fue 2.6053999999999999 ms y la menor mediana paralela fue la del grado -1, 1.1775 ms, con speedup 2.2126539278131636 y reducción 54.805404160589546%. Para 1000000, la mediana secuencial fue 22.973400000000002 ms y la menor mediana paralela fue la del grado -1, 9.7001000000000008 ms, con speedup 2.3683673364192122 y reducción 57.77682014851959%. El tamaño 50 no formó parte de ese experimento, así que no tiene mediana oficial.

En estas demostraciones la ejecución paralela tardó más que la secuencial. En el experimento controlado, varias configuraciones paralelas tuvieron mediana menor que la secuencial. Las dos lecturas describen procedimientos distintos: una pasada de demostración frente a la mediana de cinco repeticiones.

Una pasada puede verse afectada por la compilación JIT, la inicialización de `Parallel.For`, la planificación de tareas, la sincronización, la recolección de basura y la variabilidad del entorno. Esos factores no se midieron por separado en estas demostraciones, así que no se les atribuye la causa de ninguno de los tiempos anteriores.

La equivalencia de los resultados operativos se mantuvo en las cuatro demostraciones. En cada una, los nueve indicadores coincidieron, la cantidad fue la solicitada y la validación quedó aprobada.

### Protección de los resultados históricos

`Documentacion/Resultados/mediciones.csv` y `entorno.csv` siguen siendo los del 9 de diciembre de 2026. El programa no los modifica.

`--medir` sin carpeta crea `Documentacion/Resultados/ejecuciones/aaaa-mm-dd_HH-mm-ss-fff`. Si esa carpeta ya contiene resultados, usa el mismo nombre con un sufijo `-2`, `-3`, y así. Una ruta relativa se resuelve contra el directorio de trabajo, no contra otro directorio que el proceso tuviera antes. Una ruta equivalente a `Documentacion/Resultados`, aunque lleve `..` o una barra final, se rechaza. Una ruta con caracteres no válidos, o un destino que es un archivo y no una carpeta, también se rechaza y no llama al medidor. Si la carpeta ya contiene `mediciones.csv`, `entorno.csv` o `fallos-validacion.csv`, el programa termina con código 1 y no mide. La opción 5 pide la letra S; si no la recibe, no mide. Si la recibe, mide, informa y guarda en una subcarpeta nueva.

`EscritorResultadosCsv` abre cada CSV con `FileMode.CreateNew` y, en un paso distinto, escribe el contenido. Solo una `IOException` de esa apertura, cuando el archivo ya está en disco, se informa como colisión. El archivo existente no se reemplaza. Una excepción durante la escritura no se reinterpreta como colisión: `File.Exists` ya sería verdadero porque la apertura acaba de crear el archivo, y usarlo en ese momento confundiría un fallo de escritura con un nombre ocupado de antemano.

`UnauthorizedAccessException` no deriva de `IOException`. La resolución de la ruta y la exportación, incluidas las comprobaciones de carpeta histórica y de archivos ya presentes, capturan las dos por separado. El mensaje indica si falló la ruta o la escritura, y el programa devuelve error sin cerrarse de golpe. Un fallo de permisos no sustituye los CSV que ya existían.

Antes y después de las cuatro demostraciones, el SHA-256 de los dos CSV históricos coincidió. Esas demostraciones no escriben CSV.

### Archivos creados, modificados y eliminados

Creados:

- `CodigoFuente/SimuladorEntregas/Informes/ParametrosDeConsola.cs`
- `CodigoFuente/SimuladorEntregas/Informes/FormateadorResultados.cs`
- `CodigoFuente/SimuladorEntregas/Informes/PresentacionDeSimulacion.cs`
- `CodigoFuente/SimuladorEntregas/Informes/EjecutorDeSimulacion.cs`
- `CodigoFuente/SimuladorEntregas/Informes/InformeSimulacion.cs`
- `CodigoFuente/SimuladorEntregas/Informes/InformeRendimiento.cs`
- `CodigoFuente/SimuladorEntregas/Informes/InformeModelo.cs`
- `CodigoFuente/SimuladorEntregas/Informes/ProtectorDeResultados.cs`
- `CodigoFuente/SimuladorEntregas/Informes/DestinoDeResultados.cs`
- `CodigoFuente/SimuladorEntregas/Informes/AplicacionDeMedicion.cs`
- `CodigoFuente/SimuladorEntregas/Informes/MenuConsola.cs`
- `Pruebas/SimuladorEntregas.Pruebas/PruebaPresentacionResultados.cs`

Modificados: `CodigoFuente/SimuladorEntregas/Program.cs`, `CodigoFuente/SimuladorEntregas/Mediciones/EscritorResultadosCsv.cs`, `README.md`, `Documentacion/Arquitectura.md` y `Documentacion/BitacoraDesarrollo.md`.

Eliminado: `CodigoFuente/SimuladorEntregas/Informes/CapaInformes.cs`.

### Pruebas agregadas

Se conservaron las 91 pruebas anteriores y se agregaron 35. Cubren los nueve indicadores, un acumulado de más de 24 horas, los porcentajes, los nulos, la validación aprobada, la validación fallida, una cantidad procesada distinta de la solicitada, las diferencias con nulo distinto de cero, un speedup menor que 1, una reducción negativa, una eficiencia superior a 100%, la eficiencia no aplicable del grado -1, el denominador cero, las opciones de grado sin duplicados, una opción incorrecta, cantidades inválidas, la semilla y el grado, el regreso al menú, la salida, el fin de la entrada, la cancelación del experimento, la confirmación de la opción 5 con un tamaño de 8 entregas, el rechazo de una carpeta histórica u ocupada, las rutas relativas equivalentes, una ruta no válida, un destino que no es carpeta, el error de exportación, la creación exclusiva que impide reemplazar un CSV, `UnauthorizedAccessException` al resolver la ruta y al exportar, la comprobación de ruta dentro de ese manejo y un fallo de escritura que no se confunde con una colisión. Ninguna exige un tiempo concreto, permisos de administrador ni que la versión paralela sea más rápida.

La compilación en Release terminó con 0 advertencias y 0 errores. La suite quedó en 126 pruebas aprobadas, 0 fallidas y 0 omitidas.

### Limitaciones y funcionalidades pendientes

Una corrida del menú es una sola ejecución. Sus milisegundos pueden quedar por debajo o por encima de las medianas oficiales, como ocurrió en estas demostraciones, y no deben leerse como el experimento de cinco repeticiones. El grado elegido sigue sin indicar los hilos que el proceso llegó a usar. El tope de un millón solo existe en la interfaz. El informe de una simulación no se exporta a CSV; el CSV queda reservado al experimento.

La creación exclusiva impide reemplazar un CSV que ya existe. Si la escritura se interrumpe después de abrir un archivo, ese archivo puede quedar incompleto. No se borra ni se sustituye. La siguiente ejecución encuentra el nombre ocupado, informa el error y elige otro destino cuando el protector arma una carpeta nueva. `IOException` y `UnauthorizedAccessException` siguen siendo excepciones distintas.

Queda pendiente el fortalecimiento general de las pruebas, previsto para la etapa 8. Esta etapa no lo implementa.

## Etapa 8. Fortalecimiento de pruebas automatizadas

Commit: `140d194ea4f00a077640a6030c62b7f78d55edfb`

Mensaje: `pruebas: fortalecer cobertura y validacion integral`

### Objetivo

Revisar las 126 pruebas publicadas, cubrir los comportamientos que faltaban y dejar el sistema listo para el informe académico. No se cambia el modelo, no se rediseña la consola y no se repiten las 105 mediciones ni las cuatro demostraciones.

### Auditoría de las 126 pruebas

La partida fue `main` limpia, HEAD `a27af5e392c7e888dc0777da776969bb6754f3e7`, compilación Release sin advertencias y 126 pruebas aprobadas. El detalle por archivo está en `Documentacion/PlanDePruebas.md`. En resumen: 1 de estructura, 8 de tiempos, 6 del generador, 10 de la simulación secuencial, 18 de la paralela, 23 del validador, 25 de mediciones y 35 de presentación.

Ya estaban cubiertos la mediana par e impar, las cinco muestras, el calentamiento, la rotación, el speedup menor, igual y mayor que 1, la reducción negativa, el denominador cero y la eficiencia superior a 100 calculada con la fórmula estática. No se duplicaron.

### Matriz de cobertura funcional

| Componente | Ya evaluado | Hueco cerrado en esta etapa |
| --- | --- | --- |
| Tráfico | Seis combinaciones y bordes de nivel | Las 27 combinaciones, con referencia independiente |
| Probabilidad | El valor esperado 31.25 minutos, como contraste de la etapa 5 | Las 27 probabilidades, su suma y las tres clases |
| Generador | Misma semilla, lote y orden | Semillas extremas, cantidad 0 o negativa, concurrencia |
| Acumulador y secuencial | Vacío, una entrega, límites, suma en `long` | Nulos, clases uniformes, orden de combinación, invariantes |
| Paralela | Equivalencia, grados habituales, dos ejecuciones a la vez | Grado mayor que la lista, reparto no uniforme, `int.MinValue` |
| Validador | Mínimo aislado, texto de dos decimales, nulo y cero | Máximo aislado y pares que el modelo no separa |
| Medidor | Estadísticas y una corrida válida pequeña | Plan inválido y discrepancia en calentamiento o en una repetición |
| CSV | No sobrescribir, parcial, permisos | Formato, cultura, escapado, nulo y semilla única |
| Entorno | Valores guardados el 9 de diciembre | Tiempo máximo y drenaje de stderr |
| Integración | Menú y opción 5 | Simulación de 12 presentada y experimento de 6 exportado |

### Las 27 combinaciones

La referencia de la prueba aplica 1, `(tiempo * 3) / 2` y 2 sobre 480, 720 y 300 segundos. No usa `CalcularResultado` para obtener a la vez el esperado y el observado. El observado sale del escenario. N, M y C son normal, moderado y congestionado. R es rápida (hasta 1800), I es intermedia (más de 1800 y hasta 2700) y D es demorada (más de 2700).

| Tramos | Segundos | Total | Probabilidad | Clase |
| --- | --- | ---: | ---: | --- |
| N N N | 480 + 720 + 300 | 1500 | 0.216 | R |
| N N M | 480 + 720 + 450 | 1650 | 0.108 | R |
| N N C | 480 + 720 + 600 | 1800 | 0.036 | R |
| N M N | 480 + 1080 + 300 | 1860 | 0.108 | I |
| N M M | 480 + 1080 + 450 | 2010 | 0.054 | I |
| N M C | 480 + 1080 + 600 | 2160 | 0.018 | I |
| N C N | 480 + 1440 + 300 | 2220 | 0.036 | I |
| N C M | 480 + 1440 + 450 | 2370 | 0.018 | I |
| N C C | 480 + 1440 + 600 | 2520 | 0.006 | I |
| M N N | 720 + 720 + 300 | 1740 | 0.108 | R |
| M N M | 720 + 720 + 450 | 1890 | 0.054 | I |
| M N C | 720 + 720 + 600 | 2040 | 0.018 | I |
| M M N | 720 + 1080 + 300 | 2100 | 0.054 | I |
| M M M | 720 + 1080 + 450 | 2250 | 0.027 | I |
| M M C | 720 + 1080 + 600 | 2400 | 0.009 | I |
| M C N | 720 + 1440 + 300 | 2460 | 0.018 | I |
| M C M | 720 + 1440 + 450 | 2610 | 0.009 | I |
| M C C | 720 + 1440 + 600 | 2760 | 0.003 | D |
| C N N | 960 + 720 + 300 | 1980 | 0.036 | I |
| C N M | 960 + 720 + 450 | 2130 | 0.018 | I |
| C N C | 960 + 720 + 600 | 2280 | 0.006 | I |
| C M N | 960 + 1080 + 300 | 2340 | 0.018 | I |
| C M M | 960 + 1080 + 450 | 2490 | 0.009 | I |
| C M C | 960 + 1080 + 600 | 2640 | 0.003 | I |
| C C N | 960 + 1440 + 300 | 2700 | 0.006 | I |
| C C M | 960 + 1440 + 450 | 2850 | 0.003 | D |
| C C C | 960 + 1440 + 600 | 3000 | 0.001 | D |

La suma de las probabilidades es 1. El tiempo esperado, bajo independencia de los tramos, es 1875 segundos, 31.25 minutos. La probabilidad de hasta 30 minutos es 0.468. La de más de 30 y hasta 45 es 0.525. La de más de 45 es 0.007. El mínimo del modelo es 1500 segundos y el máximo es 3000. 1800 cuenta como rápida. 2700 no cuenta como demorada.

### Comparación con los históricos de la semilla 2026

No se volvió a simular. Se usaron los agregados ya publicados. La diferencia del promedio es absoluta, en segundos. La de los porcentajes está en puntos porcentuales (observado menos teórico). No se afirma independencia estadística perfecta. No hay una tolerancia aleatoria: la prueba comprueba la aritmética de esas cifras fijas. La tolerancia numérica del validador sigue siendo la igualdad exacta y no se mezcla con esta comparación.

| Entregas | Promedio publicado | Diferencia absoluta | Rápidas | Puntos | Intermedias | Puntos | Demoradas | Puntos |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 10000 | 1879.956 s | 4.956 s | 46.42 % | -0.38 | 52.90 % | 0.40 | 0.68 % | -0.02 |
| 100000 | 1876.143 s | 1.143 s | 46.707 % | -0.093 | 52.615 % | 0.115 | 0.678 % | -0.022 |
| 1000000 | 1875.23025 s | 0.23025 s | 46.7937 % | -0.0063 | 52.5036 % | 0.0036 | 0.7027 % | 0.0027 |

Los conteos publicados que producen esos porcentajes son 4642 y 68; 46707 y 678; 467937 y 7027. Las intermedias son el resto.

### Indicadores que no se separan

El promedio se calcula con la suma y la cantidad. Cada porcentaje se calcula con su conteo y la cantidad. Una prueba construye resultados en los que solo cambia la suma y comprueba que el validador registra la suma y el promedio, no el resto. Otra hace lo mismo con el conteo de rápidas y su porcentaje, y otra con el de demoradas. Si cambia la cantidad y el conteo de rápidas se mantiene, el porcentaje sí cambia, porque cambia el denominador. El máximo sí puede diferir solo cuando la suma y la clasificación se conservan: 2000, 2100 y 2600 frente a 2000, 2200 y 2500.

### Correcciones

`InformacionEntorno.EjecutarProceso` leía stdout hasta el final y solo después llamaba a `WaitForExit`. El tiempo máximo no corría mientras esa lectura esperaba, y stderr no se consumía. Ahora ambas salidas se leen a la vez. Si el proceso supera el tiempo, se termina. La espera posterior, para acabar de leer y liberar el proceso, también está acotada: son 2000 milisegundos. El tiempo total del método puede ser mayor que el tiempo máximo del proceso. Un fallo o una salida vacía devuelven nulo, y la captura lo deja como no disponible. En Windows las pruebas usan `cmd.exe`. En otros sistemas usan `/bin/sh` cuando ese archivo existe. No usan PowerShell ni un procesador concreto. El techo de la prueba de tiempo incluye lecturas y limpieza; no mide el simulador ni equivale al tiempo máximo pedido.

`entorno.csv` escribía semilla y repeticiones en el encabezado y otra vez dentro de los datos del entorno. Las exportaciones nuevas omiten esa segunda copia. El archivo del 9 de diciembre de 2026 sigue igual. Su SHA-256 no cambió.

`Campo` no citaba un valor que solo tuviera un retorno de carro. Ahora lo cita, junto con la coma, la comilla y el salto de línea.

`Convert.ToString(valor, cultura)` devuelve cadena vacía cuando el valor es nulo, así que `?? "nulo"` no actuaba. El escritor ahora distingue el nulo antes de convertirlo. Los CSV históricos no tienen `fallos-validacion.csv`.

`MedidorRendimiento` recibe un delegado opcional. Si es nulo, siguen `SimulacionSecuencial` y `SimulacionParalela`. Una prueba lo usa para devolver un resultado vacío en el calentamiento o en la primera repetición medida. En ambos casos el experimento queda no aprobado, no se agregan filas de ese tamaño y no se publica speedup. Los algoritmos de simulación no se modificaron.

La ronda ya no busca la configuración con `ReferenceEquals`. Cada posición del plan tiene su lista de muestras, así que repetir la misma instancia no mezcla los tiempos. Dos instancias distintas del mismo grado siguen produciendo dos filas. Una configuración nula lanza `ArgumentException` con el mensaje de que el plan no puede contener configuraciones nulas, y lo hace antes de medir.

El escritor tiene una prueba cuyo único carácter especial es un retorno de carro. Otra exporta un fallo de cantidad, sin diferencias de indicador: `CantidadCoincide` queda en `No`, el indicador en `Ninguno` y los dos valores en `No aplicable`. Esas pruebas usan directorios temporales.

### Pruebas incorporadas

Son 76 casos nuevos. La suite pasa de 126 a 202. Las 27 combinaciones, la distribución teórica, la comparación con los agregados históricos, las 105 mediciones, las cuatro demostraciones, la distinción entre duración simulada y tiempo computacional, y las limitaciones metodológicas de las etapas anteriores se conservan.

- `PruebaCombinacionesDeTrafico`: 30. Las 27 combinaciones, los extremos 1500 y 3000, la distribución y la comparación histórica.
- `PruebaExtremosDeGeneracion`: 9.
- `PruebaExtremosDeSimulacion`: 9.
- `PruebaIndicadoresRelacionados`: 5.
- `PruebaMedidorDeExtremos`: 8.
- `PruebaEscritorResultadosCsv`: 6.
- `PruebaInformacionEntorno`: 7.
- `PruebaIntegracionDeFlujos`: 2.

### Cobertura

Con `coverlet.collector` 6.0.4, ya referenciado, y sin paquetes nuevos:

- Líneas: 91.10 % (1280 de 1405; tasa 0.9110).
- Ramas: 81.06 % (501 de 618; tasa 0.8106).

`GeneradorEscenarios`, `SimulacionSecuencial`, `SimulacionParalela`, `ValidadorResultados`, `AcumuladorResultados` y `EstadisticasMedicion` quedaron en tasa de líneas 1. `Program.Main` quedó en 0: las pruebas llaman al menú y a `--medir` sin abrir el proceso. La clase `InformacionEntorno` quedó en tasa de líneas 0.5578 porque `Capturar` y las consultas al equipo no se ejecutan. `ParametrosDeConsola` solo tiene constantes. No se buscó el 100 %. El reporte no se publica.

### Compilación y estabilidad

Release: 0 advertencias y 0 errores. La ejecución posterior a esa compilación aprobó 202, con 0 fallidas y 0 omitidas, en 3 s. Tres ejecuciones seguidas, sin recompilar entre ellas, repitieron 202 aprobadas, 0 fallidas y 0 omitidas, con 3 s informados por xUnit en cada una.

Debug: 0 advertencias y 0 errores. 202 aprobadas, 0 fallidas, 0 omitidas, duración informada de 4 s.

No hubo fallos intermitentes. Esas duraciones no describen el rendimiento de los algoritmos.

### Limitaciones

Sigue sin probarse cada rechazo de constructor (cantidad negativa de indicadores, nombre vacío, más diferencias que indicadores). `Capturar` depende del equipo y no se fuerza. Contar accesos no sustituye una prueba formal de ausencia de carreras. La comparación teórica no es una prueba de independencia estadística. El tiempo máximo de un proceso auxiliar no es el tiempo total del método, porque la limpieza añade una espera acotada.

Queda pendiente el informe académico definitivo, previsto para la etapa 9. Esta etapa no lo redacta.

### Archivos

Creados:

- `Pruebas/SimuladorEntregas.Pruebas/PruebaCombinacionesDeTrafico.cs`
- `Pruebas/SimuladorEntregas.Pruebas/PruebaExtremosDeGeneracion.cs`
- `Pruebas/SimuladorEntregas.Pruebas/PruebaExtremosDeSimulacion.cs`
- `Pruebas/SimuladorEntregas.Pruebas/PruebaIndicadoresRelacionados.cs`
- `Pruebas/SimuladorEntregas.Pruebas/PruebaMedidorDeExtremos.cs`
- `Pruebas/SimuladorEntregas.Pruebas/PruebaEscritorResultadosCsv.cs`
- `Pruebas/SimuladorEntregas.Pruebas/PruebaInformacionEntorno.cs`
- `Pruebas/SimuladorEntregas.Pruebas/PruebaIntegracionDeFlujos.cs`
- `Documentacion/PlanDePruebas.md`

Modificados: `CodigoFuente/SimuladorEntregas/Mediciones/EscritorResultadosCsv.cs`, `CodigoFuente/SimuladorEntregas/Mediciones/InformacionEntorno.cs`, `CodigoFuente/SimuladorEntregas/Mediciones/MedidorRendimiento.cs`, `CodigoFuente/SimuladorEntregas/SimuladorEntregas.csproj`, `README.md`, `Documentacion/Arquitectura.md` y `Documentacion/BitacoraDesarrollo.md`.

No se eliminó ningún archivo. No se modificaron `SimulacionSecuencial.cs`, `SimulacionParalela.cs`, `mediciones.csv` ni `entorno.csv`.

## Etapa 9. Documentación final y preparación de la entrega

Esta etapa está en el trabajo local y todavía no tiene commit. No se inventa el SHA. El mensaje previsto, a la espera de aprobación, es `documentacion: consolidar informe y entrega final`.

### Objetivos

Consolidar la documentación, contrastar el mandato con el código y preparar la entrega sin cambiar algoritmos, pruebas, modelo ni resultados históricos.

### Estado inicial

Rama `main`, árbol limpio, HEAD `140d194ea4f00a077640a6030c62b7f78d55edfb`, igual que `origin/main`. Los ocho commits anteriores permanecen publicados. Compilación Release: 0 advertencias y 0 errores. Pruebas Release: 202 aprobadas, 0 fallidas y 0 omitidas.

SHA-256 de `Documentacion/Resultados/mediciones.csv`: `50351E407EBCF7E6695C68B99494BB961691CC05F67CFC9E120AB4C1CEF9B436`.

SHA-256 de `Documentacion/Resultados/entorno.csv`: `2592347E62E2268D9BB530B1D91DC36DA3211147B016BA0CCE2B990806AF6E44`.

### Documentos creados

- `Documentacion/CumplimientoDeRequisitos.md`
- `Documentacion/ProgramacionParalela.md`
- `Documentacion/AnalisisDeResultados.md`
- `Documentacion/ManualDeUsuario.md`
- `Documentacion/GuiaDeDemostracion.md`
- `Documentacion/InformeFinal.md`

### Documentos modificados

- `README.md`
- `Documentacion/Arquitectura.md`
- `Documentacion/PlanDePruebas.md`
- `Documentacion/BitacoraDesarrollo.md`

### Verificación de requisitos

`CumplimientoDeRequisitos.md` relaciona cada punto del mandato con archivo, clase, método, prueba o evidencia. No asigna una calificación. El informe de Word o PDF y los datos de portada siguen pendientes.

### Revisión de resultados históricos

Se recalcularon mediana, promedio, mínimo, máximo, speedup, eficiencia nominal y reducción de las 21 filas a partir de las cinco muestras. El recálculo coincidió con los valores guardados. Las cifras a cuatro decimales del resumen son lecturas de esos valores, no una segunda medición. No se repitieron las 105 mediciones ni las cuatro demostraciones.

### Verificación final del proyecto

Los enlaces internos de Markdown resuelven a archivos existentes. Los comandos del README coinciden con `SimuladorEntregas.slnx`, `CodigoFuente/SimuladorEntregas` y el argumento `--medir`. No se modificó código de producción ni pruebas. Los SHA-256 de los dos CSV históricos se mantuvieron. No hay archivos temporales ni credenciales en los documentos.

`dotnet build -c Release`: 0 advertencias y 0 errores.

`dotnet test -c Release --no-build`: 202 aprobadas, 0 fallidas y 0 omitidas.

`git diff --check` no informó espacios finales. La rama sigue en `main`, alineada con `origin/main` en el commit publicado. Los cambios de esta etapa están sin commit.

### Limitaciones

El modelo no representa tráfico real. La fracción 0.90 de Amdahl no fue medida. Las pruebas no demuestran ausencia absoluta de errores ni de carreras. `entorno.csv` histórico conserva la semilla y las repeticiones repetidas. La demostración oral y el documento institucional definitivo no forman parte de este commit previsto.

### Estado pendiente de publicación

No hay commit ni push de esta etapa. Se espera la aprobación antes de publicar.
