# Plan de pruebas

Estrategia de la etapa 8. El marco sigue siendo xUnit. No se fija una cantidad mínima de pruebas nuevas: cada caso cubre un comportamiento que las 126 pruebas anteriores no comprobaban, o cierra un defecto demostrado en la exportación y en la consulta del entorno.

La duración de la suite no es una medición de los algoritmos. Las 105 mediciones del 9 de diciembre de 2026 y las cuatro demostraciones de consola no se repiten.

## Estado de partida

Rama `main`, árbol limpio, HEAD `a27af5e392c7e888dc0777da776969bb6754f3e7`. Compilación Release con 0 advertencias y 0 errores. 126 pruebas aprobadas, 0 fallidas y 0 omitidas.

Esas 126 se repartían así:

| Archivo | Casos | Qué cubría |
| --- | ---: | --- |
| `PruebaDeEstructura` | 1 | Nombre del ensamblado |
| `PruebaTiemposDeEntrega` | 8 | Seis casos canónicos y rechazos de tráfico |
| `PruebaGeneradorEscenarios` | 6 | Misma semilla, orden, lote, rango 0–99 |
| `PruebaSimulacionSecuencial` | 10 | Seis escenarios, vacío, uno, límites 30 y 45, suma en `long` |
| `PruebaSimulacionParalela` | 18 | Equivalencia, grados válidos e inválidos, concurrencia, acumuladores vacíos |
| `PruebaValidadorResultados` | 23 | Nueve indicadores, nulo distinto de cero, redondeo visual, listas grandes |
| `PruebaMedicionesRendimiento` | 25 | Mediana par e impar, speedup, eficiencia, reducción, calentamiento y rotación |
| `PruebaPresentacionResultados` | 35 | Menú, informes, protección de CSV, permisos y escritura parcial |
| Total | 126 | |

## Matriz de cobertura funcional

| Componente | Comportamiento ya evaluado | Extremos ya cubiertos | Pendiente antes de la etapa 8 | Pruebas nuevas |
| --- | --- | --- | --- | --- |
| Modelo de tráfico | Seis combinaciones canónicas y los bordes 0, 59, 60, 89, 90 y 99 | Tráfico fuera de 0–99 | Las 27 combinaciones y su probabilidad conjunta | `PruebaCombinacionesDeTrafico` |
| Generador | Reproducibilidad, lote frente a llamada individual, otra semilla con 20 escenarios | Tráfico dentro de rango | Semilla 0, negativa, `int.MinValue` e `int.MaxValue`; cantidad 0 y negativa; identificadores extremos; generación concurrente | `PruebaExtremosDeGeneracion` |
| Simulación y acumulador | Vacío, una entrega, límites, un millón de 3000 s, combinación de partes | Suma mayor que `int.MaxValue` | Lista nula, elemento nulo, todas rápidas, todas demoradas, varios acumuladores en distinto orden, invariantes | `PruebaExtremosDeSimulacion` |
| Simulación paralela | Grados -1, 1, 2 y 4; 0, -2 y -100; dos listas a la vez; acceso único en 10 000 | No exige un número de hilos | Grado mayor que la cantidad, cantidad no divisible, `int.MaxValue` como grado válido e `int.MinValue` como inválido | `PruebaExtremosDeSimulacion` |
| Validador | Diferencia aislada del mínimo, varias diferencias, promedio oculto por el texto, nulo frente a cero, colección inmutable | No usa tolerancia | Máximo aislado; pares que no pueden separarse (suma y promedio, conteo y porcentaje, cantidad y promedio) | `PruebaIndicadoresRelacionados` |
| Mediciones | Mediana, cinco muestras, rotación, speedup menor, igual y mayor que 1, eficiencia sobre 100 por la fórmula estática, denominador cero, validación fallida en `ResultadoMedicion.Crear` | Plan sin procesadores, grado 0 y -2 | El objeto con eficiencia superior a 100; mediana no finita; planes vacíos, sin secuencial o con dos secuenciales; dos paralelas del mismo grado; fallo real del medidor en calentamiento y en una repetición | `PruebaMedidorDeExtremos` |
| CSV | No reemplazar, escritura parcial, `IOException` y `UnauthorizedAccessException` desde la presentación | Destino histórico y carpeta ocupada | Encabezados, columnas, cinco muestras, cultura, `No aplicable`, comillas, comas, saltos, retorno de carro, nulo en diferencias, una sola semilla | `PruebaEscritorResultadosCsv` |
| Entorno | El CSV histórico guarda lo que devolvió el equipo | No había prueba del tiempo máximo | Timeout, stderr, código de salida, ejecutable ausente, texto no disponible | `PruebaInformacionEntorno` |
| Integración | Menú con 30 entregas y opción 5 con 8 | No exige que la paralela sea más rápida | Informe de una simulación de 12 y CSV de un experimento de 6 | `PruebaIntegracionDeFlujos` |

## Reglas que las pruebas no deben suponer

- Dos semillas distintas no tienen que diferir en cada identificador.
- Dos identificadores distintos no tienen que tener tráficos distintos.
- `Parallel.For` no tiene que usar tantos hilos como el grado máximo.
- Contar un acceso por índice no demuestra, por sí solo, que no haya condiciones de carrera. La comparación exacta con la secuencial es la comprobación de resultados.
- Una cercanía al 46.8 % o al 0.7 % no se usa como umbral aleatorio. La comparación con 10 000, 100 000 y 1 000 000 usa los agregados ya publicados de la semilla 2026.
- Ninguna prueba exige que la versión paralela sea más rápida.

## Distribución teórica

La referencia de las 27 combinaciones está en las pruebas y no llama a `CalcularResultado` para fabricar el valor esperado. Los multiplicadores enteros son 1, `(tiempo * 3) / 2` y 2. Las bases son 480, 720 y 300 segundos.

Con tráficos independientes, las probabilidades 0.60, 0.30 y 0.10 dan:

- Suma de las 27 probabilidades: 1.
- Tiempo esperado: 1875 segundos, 31.25 minutos.
- Hasta 30 minutos, incluido el empate en 1800: 0.468.
- Más de 30 y hasta 45, incluido el empate en 2700: 0.525.
- Más de 45 minutos: 0.007.

El mínimo de las 27 es 1500 segundos y el máximo es 3000. Exactamente 1800 es rápida. Exactamente 2700 no es demorada.

Esos porcentajes describen el modelo bajo independencia. Acercarse a ellos en una simulación no demuestra independencia estadística perfecta.

## Correcciones que las pruebas sostienen

- `EjecutarProceso` lee stdout y stderr a la vez y respeta el tiempo máximo. Si no hay dato, el resultado es nulo y la captura lo informa como no disponible.
- `entorno.csv` nuevo escribe semilla y repeticiones una sola vez. El archivo histórico no se regenera.
- Un retorno de carro dentro de un campo se cita.
- Un nulo en `fallos-validacion.csv` se escribe `nulo`. `Convert.ToString` con cultura devolvía cadena vacía y el `??` no lo veía.
- `MedidorRendimiento` acepta un delegado opcional. La aplicación no lo usa. Sirve para provocar una discrepancia sin tocar los algoritmos. El tamaño fallido no publica speedup, eficiencia ni reducción.
- Cada posición del plan guarda sus propias muestras. Repetir la misma instancia de `ConfiguracionMedicion` ya no comparte el acumulador. Dos instancias distintas del mismo grado siguen siendo dos filas.
- Un elemento nulo del plan lanza `ArgumentException` antes de medir.
- Un campo cuyo único carácter especial es un retorno de carro se cita. Un fallo sin diferencias de indicador y con cantidad distinta se exporta con `CantidadCoincide` en `No`, indicador `Ninguno` y valores `No aplicable`.
- Las pruebas del proceso auxiliar usan `cmd.exe` en Windows y `/bin/sh` en otros sistemas, si ese archivo existe. La espera de las lecturas y la limpieza está acotada a 2000 milisegundos. El tiempo total del método puede superar el tiempo máximo del proceso.

## Cobertura instrumental

`coverlet.collector` 6.0.4 ya estaba en el proyecto de pruebas. No se agregó otro paquete. El reporte de Release, con `dotnet test -c Release --collect:"XPlat Code Coverage"`, dio:

- Líneas: tasa 0.9110, esto es 1280 de 1405, 91.10 %.
- Ramas: tasa 0.8106, esto es 501 de 618, 81.06 %.

El archivo de cobertura quedó fuera del repositorio. No se persigue el 100 %. `Program.Main` y `InformacionEntorno.Capturar` siguen sin ejecutarse desde las pruebas: el primero solo elige menú o `--medir`, y el segundo consulta el equipo. `ParametrosDeConsola` solo declara constantes; coverlet marca sin visitas la línea del arreglo de tamaños oficiales, que otras clases ya consumen. Los rechazos de argumentos negativos o de nombres vacíos en varios constructores tampoco se fuerzan todos.

## Verificación de esta etapa

Compilación Release y Debug: 0 advertencias y 0 errores.

La primera ejecución Release, después de compilar, aprobó 202, con 0 fallidas y 0 omitidas. xUnit informó 3 s.

Tres ejecuciones consecutivas en Release, sin recompilar entre ellas: 202 aprobadas, 0 fallidas, 0 omitidas. La duración informada por xUnit fue de 3 s en cada una.

Debug: compilación con 0 advertencias y 0 errores. 202 aprobadas, 0 fallidas, 0 omitidas, duración informada de 4 s.

No apareció una prueba intermitente.

## Consolidación de la etapa 9

La etapa 8 incorporó 76 pruebas. La suite pasó de 126 a 202. En la verificación inicial de la etapa 9, Release compiló con 0 advertencias y 0 errores, y `dotnet test -c Release --no-build` aprobó 202, con 0 fallidas y 0 omitidas.

Las tasas instrumentales reportadas por coverlet siguen siendo las de la etapa 8: líneas 0.9110 y ramas 0.8106. Esas tasas, llevadas a porcentaje con dos decimales, son 91.10 % y 81.06 %. El cociente de los conteos es otro número: 1280 / 1405 = 0.911032… y 501 / 618 = 0.810679…. La diferencia está en el redondeo del atributo del reporte. No se reemplaza la tasa reportada por el cociente, ni se presenta 91.10 % como si fuera 1280 / 1405 calculado con más decimales.

Quedan sin cobertura completa `Programa.Main`, `InformacionEntorno.Capturar` y varios rechazos de constructores que no se invocan. `ParametrosDeConsola` es un conjunto de constantes. Las pruebas no demuestran la ausencia absoluta de errores ni de condiciones de carrera. El conteo de accesos de la lista instrumentada no es esa demostración.
