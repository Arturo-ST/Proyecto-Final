# Guía de demostración

Propuesta para una exposición individual de unos 5 a 8 minutos. Esa duración es una organización de esta guía, no un requisito del profesor. Toda la demostración puede hacerse con el código y con los resultados ya publicados. No hace falta regenerar los CSV históricos ni repetir las cuatro corridas de consola.

## 1. Problema

Una empresa de mensajería necesita resumir muchas entregas: cuántas son, cuánto tiempo simulado acumulan, cuál es la más corta, cuál es la más larga, cuántas llegan en 30 minutos o menos y cuántas superan 45 minutos. El mismo resumen debe existir en forma secuencial y en forma paralela, y ambos resultados deben coincidir.

## 2. Modelo

Mostrar la opción 6 del menú, o la sección del modelo en `Documentacion/InformeFinal.md`. Tres tramos de 480, 720 y 300 segundos. Tráfico de 0 a 99, con multiplicadores 1, 1.5 y 2. Mínimo 1500, máximo 3000, esperado 1875 segundos. Decir que es un modelo de clase, no un pronóstico de tráfico.

## 3. Arquitectura

Señalar las carpetas `Modelos`, `Servicios`, `Mediciones` e `Informes`. `Programa` abre el menú o `--medir`. La generación ocurre antes de los dos recorridos. El diagrama general está en `Documentacion/Arquitectura.md`.

## 4. Implementación secuencial

Abrir `SimulacionSecuencial.Ejecutar`. Un acumulador, un `foreach`, `Agregar` y, al terminar, `CrearResultado`. El método no genera escenarios ni consulta la semilla.

## 5. Implementación paralela

Abrir `SimulacionParalela.Ejecutar`. El mismo intervalo de índices, `Parallel.For` y `ParallelOptions`. Subrayar que el grado es un tope. El valor -1 no significa un hilo negativo: conserva el comportamiento predeterminado de .NET.

## 6. Acumuladores locales y lock

En el mismo método, mostrar `localInit`, el `Agregar` sin `lock` y el `lock` que envuelve solo `Combinar`. Explicar que el promedio se calcula después, en `ResultadoSimulacion`, porque es un cociente de los totales.

## 7. Simulación

Ejecutar la opción 1 con Enter y Enter, si se desea una corrida en vivo. Esa corrida será una muestra individual. Si el tiempo paralelo sale mayor que el secuencial, se informa así: ya ocurrió en las cuatro demostraciones guardadas. La validación de indicadores es independiente de ese tiempo.

Si no conviene esperar, leer los indicadores históricos de 10000 entregas con semilla 2026: suma 18799560 segundos, mínimo 1500, máximo 3000, 4642 rápidas y 68 demoradas. Esos indicadores salieron de la etapa de validación, no de una medición nueva.

## 8. Validación

Mostrar que `ValidadorResultados.Comparar` revisa nueve indicadores con igualdad exacta y no se detiene en la primera diferencia. En el experimento, las 21 filas dicen `Aprobada`.

## 9. Rendimiento histórico

Abrir `Documentacion/Resultados/mediciones.csv` o `Documentacion/AnalisisDeResultados.md`. Resumir, como lectura a cuatro decimales de los valores guardados:

- 10000: secuencial 0.5314 ms; mejor grado 2, mediana 0.4550 ms; speedup aproximado 1.1679.
- 100000: secuencial 2.6054 ms; mejor grado automático, mediana 1.1775 ms; speedup aproximado 2.2127.
- 1000000: secuencial 22.9734 ms; mejor grado automático, mediana 9.7001 ms; speedup aproximado 2.3684; reducción aproximada 57.78 %.

Mencionar que las cuatro demostraciones individuales tuvieron speedup menor que 1 y que no se promedian con estas medianas.

## 10. Conclusiones

Los dos algoritmos pueden producir los mismos indicadores. El beneficio de tiempo aparece en el protocolo de cinco repeticiones y crece con el tamaño, sin acercarse al grado máximo. La eficiencia nominal no es ocupación del procesador. La fracción de Amdahl usada en el ejemplo no se midió.

## Preguntas probables

**¿Qué hace `Parallel.For` aquí?** Recorre cada índice de la lista una vez, en particiones que administra .NET, con un acumulador local por partición. El programa fija el tope en `MaxDegreeOfParallelism` y no elige los hilos.

**¿Dónde habría una condición de carrera?** Si varias particiones llamaran a `Agregar` sobre el mismo acumulador. El código no hace eso. Cada partición escribe su acumulador y solo `Combinar` toca el global, dentro del `lock`.

**¿Por qué el `lock` no envuelve todo el cuerpo?** Porque el cálculo de la entrega no usa estado compartido mutable. Ampliar el `lock` a `CalcularResultado` serializaría el trabajo que se quería repartir. El diseño deja el `lock` en la unión de los totales.

**¿Qué se reduce?** Cantidad, suma de segundos, mínimo, máximo y los dos conteos. No se reducen promedios ni porcentajes. Esos cocientes se calculan una vez, con los totales ya combinados. Promediar promedios de particiones de distinto tamaño daría otro resultado.

**¿Qué es el speedup?** La mediana secuencial dividida por la mediana paralela de las mismas cinco repeticiones y la misma lista de ese tamaño. Un speedup de 2 significa que la mediana paralela fue la mitad, no que se usaran dos núcleos al 100 %.

**¿Por qué la eficiencia puede pasar de 100 %?** Porque es `speedup / grado × 100`. Con grado 1, cualquier speedup mayor que 1 produce más de 100 %. En 100000 entregas el grado 1 tiene eficiencia nominal `105.22192157021122` %. Es una relación entre medianas. No es una sonda de utilización del procesador.

**¿Por qué el grado -1 no tiene eficiencia?** No hay un entero positivo estable que sirva de denominador. El programa escribe `No aplicable`.

**¿La ley de Amdahl explica los 2.37 de speedup?** La fórmula, con una fracción hipotética de 0.90 y grado 4, da aproximadamente 3.0769. Sirve para ilustrar el límite. La fracción del programa no se midió, así que no se presenta como causa demostrada de la tabla.

**¿Cuánta memoria añade el paralelo?** La lista sigue siendo proporcional a la cantidad de entregas. Se añaden los acumuladores locales y las estructuras de `Parallel.For`. No hay un acumulador reservado por cada núcleo físico, y no se midió el tamaño de esas estructuras en el experimento.

**¿La semilla 2026 hace único el resultado?** Hace reproducible la serie usada en los CSV y en las demostraciones. Otro identificador con la misma semilla deriva otra semilla de `Random`. No se afirma que dos semillas distintas produzcan siempre escenarios distintos.

**¿`IReadOnlyList` evita las carreras?** Evita que `Ejecutar` escriba la lista a través de esa referencia. No impide que el dueño de la lista la modifique por otra referencia. La aplicación no la modifica durante el recorrido.
