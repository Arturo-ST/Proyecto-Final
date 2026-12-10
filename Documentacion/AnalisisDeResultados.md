# Análisis de resultados

Fuente única: `Documentacion/Resultados/mediciones.csv` y `Documentacion/Resultados/entorno.csv`, generados el 9 de diciembre de 2026. Esta etapa recalculó mediana, promedio, mínimo, máximo, speedup, eficiencia nominal y reducción a partir de las cinco muestras de cada fila. Las 21 filas coincidieron con los valores guardados. No se modificaron los archivos ni se repitió el experimento.

Las columnas de mediana, promedio, mínimo, máximo, speedup, eficiencia y reducción copian el CSV. La columna de muestras se lee a cuatro decimales para poder mostrarla; el recálculo usó los cinco valores guardados, no esa lectura. Cuando un resumen dice 0.5314 ms, es la lectura a cuatro decimales de `0.53139999999999998`. No es otra medición.

## Protocolo

| Dato | Valor histórico |
| --- | --- |
| Semilla | 2026 |
| Tamaños | 10000, 100000 y 1000000 |
| Configuraciones por tamaño | 7: secuencial, grados 1, 2, 4, 8, 12 y -1 |
| Repeticiones cronometradas | 5 por configuración |
| Mediciones cronometradas | 105 |
| Filas con validación | 21, todas `Aprobada` |
| Calentamiento | Una ejecución por configuración, fuera del cronómetro y fuera de las estadísticas |
| Orden | En la ronda r, contada desde cero, se empieza por el índice `r módulo 7` y se sigue en ciclo |
| Medida de comparación | Mediana de las cinco muestras |
| Procesador | 12th Gen Intel(R) Core(TM) i5-1235U |
| Núcleos físicos informados | 10 |
| Procesadores lógicos | 12 en el sistema y 12 para .NET |
| Memoria | 16806248448 bytes (15.65203857421875 GiB) |
| Sistema | `Microsoft Windows 10.0.26300` |
| Proceso | X64, Release, sin depurador, runtime .NET 10.0.9, SDK 10.0.301 |
| Frecuencia de `Stopwatch` | 10000000 |
| Fecha | 2026-12-09 18:47:07 -04:00 |

`entorno.csv` repite las filas de semilla y de repeticiones. Esa repetición pertenece a la exportación de aquella fecha. No se reescribe.

Todas las muestras se conservan, incluidas las que se alejan del resto. En 10000 entregas, el grado 4 tiene una muestra de `2.0091999999999999` ms y el grado 12 tiene una de `5.7927` ms. Entran en el promedio, el mínimo y el máximo. La mediana queda en la tercera muestra ordenada y no las convierte en el valor de comparación.

## 10000 entregas

Mediana secuencial: `0.53139999999999998` ms.

| Configuración | Grado | Muestras en ms | Mediana | Promedio | Mínimo | Máximo | Speedup | Eficiencia nominal | Reducción |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Secuencial | No aplicable | 0.4566; 0.6675; 0.6661; 0.5314; 0.5167 | 0.53139999999999998 | 0.56766000000000005 | 0.45660000000000001 | 0.66749999999999998 | Referencia | No aplicable | Referencia |
| Paralela | 1 | 0.5004; 0.6073; 0.7188; 0.7257; 0.4751 | 0.60729999999999995 | 0.60546 | 0.47510000000000002 | 0.72570000000000001 | 0.87502058290795326 | 87.502058290795333 % | -14.283025969138119 % |
| Paralela | 2 | 0.4550; 0.5378; 0.5738; 0.4339; 0.4515 | 0.45500000000000002 | 0.4904 | 0.43390000000000001 | 0.57379999999999998 | 1.1679120879120879 | 58.395604395604394 % | 14.37711704930372 % |
| Paralela | 4 | 0.4494; 0.4125; 0.5336; 0.5172; 2.0092 | 0.51719999999999999 | 0.78437999999999997 | 0.41249999999999998 | 2.0091999999999999 | 1.0274555297757153 | 25.686388244392884 % | 2.6721866767030469 % |
| Paralela | 8 | 0.5009; 0.4052; 0.4855; 0.4590; 0.4988 | 0.48549999999999999 | 0.46988000000000002 | 0.4052 | 0.50090000000000001 | 1.094541709577755 | 13.681771369721938 % | 8.6375611592021073 % |
| Paralela | 12 | 0.4885; 5.7927; 0.4786; 0.5114; 0.5109 | 0.51090000000000002 | 1.5564200000000001 | 0.47860000000000003 | 5.7927 | 1.0401252691329026 | 8.6677105761075222 % | 3.8577342867896056 % |
| Paralela | -1 | 0.5027; 0.6296; 0.4823; 0.4825; 0.5667 | 0.50270000000000004 | 0.53276000000000001 | 0.48230000000000001 | 0.62960000000000005 | 1.0570917047941117 | No aplicable | 5.400828001505448 % |

La menor mediana paralela es la del grado 2: `0.45500000000000002` ms. El speedup es `1.1679120879120879`, aproximadamente 1.1679. La reducción es `14.37711704930372` %.

## 100000 entregas

Mediana secuencial: `2.6053999999999999` ms.

| Configuración | Grado | Muestras en ms | Mediana | Promedio | Mínimo | Máximo | Speedup | Eficiencia nominal | Reducción |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Secuencial | No aplicable | 3.7027; 2.2893; 3.6909; 2.3342; 2.6054 | 2.6053999999999999 | 2.9244999999999997 | 2.2892999999999999 | 3.7027000000000001 | Referencia | No aplicable | Referencia |
| Paralela | 1 | 2.609; 2.0367; 4.1486; 2.3924; 2.4761 | 2.4761000000000002 | 2.7325600000000003 | 2.0367000000000002 | 4.1486000000000001 | 1.0522192157021122 | 105.22192157021122 % | 4.9627696323021322 % |
| Paralela | 2 | 1.6273; 2.4035; 1.3486; 2.7061; 1.5186 | 1.6273 | 1.9208199999999997 | 1.3486 | 2.7061000000000002 | 1.6010569655257174 | 80.052848276285872 % | 37.54126045904659 % |
| Paralela | 4 | 1.1921; 1.8567; 0.8523; 1.5179; 0.9690 | 1.1920999999999999 | 1.2776000000000001 | 0.85229999999999995 | 1.8567 | 2.1855549031121551 | 54.638872577803873 % | 54.245029554003224 % |
| Paralela | 8 | 0.9776; 1.5749; 1.0869; 1.2879; 1.6622 | 1.2879 | 1.3179000000000003 | 0.97760000000000002 | 1.6621999999999999 | 2.0229831508657505 | 25.287289385821882 % | 50.56805097106011 % |
| Paralela | 12 | 1.2728; 1.5915; 1.2199; 0.9672; 0.9397 | 1.2199 | 1.1982200000000001 | 0.93969999999999998 | 1.5914999999999999 | 2.135748831871465 | 17.797906932262208 % | 53.178014892147075 % |
| Paralela | -1 | 1.1775; 0.9457; 1.1656; 1.5197; 1.2796 | 1.1775 | 1.2176199999999999 | 0.94569999999999999 | 1.5197000000000001 | 2.2126539278131636 | No aplicable | 54.805404160589546 % |

La menor mediana paralela es la del grado -1: `1.1775` ms. El speedup es `2.2126539278131636`, aproximadamente 2.2127. La reducción es `54.805404160589546` %.

## 1000000 entregas

Mediana secuencial: `22.973400000000002` ms.

| Configuración | Grado | Muestras en ms | Mediana | Promedio | Mínimo | Máximo | Speedup | Eficiencia nominal | Reducción |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Secuencial | No aplicable | 22.3029; 22.9734; 23.5654; 22.8484; 27.3692 | 22.973400000000002 | 23.811860000000003 | 22.302900000000001 | 27.369199999999999 | Referencia | No aplicable | Referencia |
| Paralela | 1 | 25.2223; 28.6855; 23.3776; 24.6713; 25.4379 | 25.222300000000001 | 25.478920000000002 | 23.377600000000001 | 28.685500000000001 | 0.91083683882913136 | 91.083683882913135 % | -9.7891474487885954 % |
| Paralela | 2 | 16.7297; 17.3509; 16.3135; 17.5664; 13.0566 | 16.729700000000001 | 16.203420000000001 | 13.0566 | 17.566400000000002 | 1.3732105178215988 | 68.660525891079942 % | 27.177953633332464 % |
| Paralela | 4 | 11.8351; 25.6513; 9.5575; 11.1066; 12.9840 | 11.835100000000001 | 14.226900000000001 | 9.5574999999999992 | 25.651299999999999 | 1.9411242828535458 | 48.528107071338646 % | 48.483463483855246 % |
| Paralela | 8 | 11.7746; 11.9466; 10.2042; 10.4566; 10.6797 | 10.6797 | 11.01234 | 10.2042 | 11.9466 | 2.1511278406696817 | 26.889098008371022 % | 53.512758233435186 % |
| Paralela | 12 | 11.3470; 11.2382; 9.5483; 11.0515; 10.8979 | 11.051500000000001 | 10.81658 | 9.5482999999999993 | 11.347 | 2.078758539564765 | 17.322987829706374 % | 51.894364787101601 % |
| Paralela | -1 | 9.1168; 9.1361; 10.8629; 9.7001; 10.0442 | 9.7001000000000008 | 9.7720200000000013 | 9.1167999999999996 | 10.8629 | 2.3683673364192122 | No aplicable | 57.77682014851959 % |

La menor mediana paralela es la del grado -1: `9.7001000000000008` ms. El speedup es `2.3683673364192122`, aproximadamente 2.3684. La reducción es `57.77682014851959` %, aproximadamente 57.78 %. El grado 8, con mediana `10.6797` ms, supera al grado 12, con mediana `11.051500000000001` ms.

## Lectura de las fórmulas

Speedup = mediana secuencial / mediana paralela.

Eficiencia nominal = speedup / grado máximo × 100, solo si el grado es un entero positivo. El grado -1 y la fila secuencial quedan en `No aplicable`.

Reducción = (mediana secuencial − mediana paralela) / mediana secuencial × 100. Puede ser negativa.

La eficiencia de `105.22192157021122` % del grado 1 con 100000 entregas sale de un speedup de `1.0522192157021122` dividido por 1. Es el resultado de la fórmula. No es una medición de utilización del procesador. En ese tamaño, la mediana del grado 1 quedó por debajo de la mediana secuencial; en 10000 y en 1000000 quedó por encima. La diferencia cabe en la variabilidad de cinco muestras y en el costo fijo de `Parallel.For`.

El modo automático no tiene un grado positivo acordado que sirva de denominador. `MaxDegreeOfParallelism = -1` delega el tope en .NET. Sin ese denominador, la eficiencia nominal no se calcula.

## Por qué el resultado no escala con el grado

En los tres tamaños, pasar de grado 1 a grados mayores reduce la mediana hasta cierto punto, y después la mejora se detiene o se revierte. Con 1000000 entregas, el grado 8 mejora al grado 4, y el grado 12 no mejora al grado 8. El speedup máximo observado en esa tabla es aproximadamente 2.37, lejos de 8 o de 12.

Razones compatibles con el diseño y con las muestras:

- El grado 1 añade planificación, acumulador local y `lock` a un recorrido que sigue limitado a un participante. En dos de los tres tamaños su mediana fue peor que la secuencial.
- Más participantes aumentan la coordinación, el tráfico de memoria y la posibilidad de que una muestra tarde más. La muestra de `5.7927` ms con grado 12 y 10000 entregas mueve el promedio, aunque la mediana permanece cerca de 0.51 ms.
- El trabajo de cada entrega es pequeño frente al costo de repartirlo. La mejora relativa crece con el tamaño: aproximadamente 1.17 con 10000, 2.21 con 100000 y 2.37 con 1000000, siempre tomando la mejor mediana paralela.
- La ley de Amdahl muestra que una fracción no paralela limita el speedup. Aquí no se midió esa fracción, así que la ley no se usa como causa demostrada.

## Demostraciones que no entran en estas medianas

El menú, el 9 de diciembre de 2026, también ejecutó cuatro simulaciones individuales con semilla 2026 y grado -1. En las cuatro, el tiempo paralelo fue mayor que el secuencial:

| Entregas | Secuencial ms | Paralelo ms | Speedup de esa corrida |
| ---: | ---: | ---: | ---: |
| 10000 | 4.0028 | 21.3128 | 0.1878 |
| 100000 | 11.6501 | 17.8482 | 0.6527 |
| 1000000 | 49.4925 | 123.2885 | 0.4014 |
| 50 | 1.0378 | 14.0625 | 0.0738 |

Esos cuatro tiempos son una ejecución cada uno, sin las cinco rondas ni la mediana del experimento. No se mezclan con las tablas anteriores. No se ocultan: la versión paralela fue más lenta en esas demostraciones. La diferencia puede deberse al costo de iniciar el recorrido paralelo, a la ausencia del protocolo de cinco muestras y a la variabilidad del entorno. No se atribuye a un factor concreto, como el JIT, porque ese factor no se midió por separado.

Los indicadores de las entregas sí coincidieron en esas cuatro corridas. El tiempo de cómputo y el resultado de la simulación son datos distintos.
