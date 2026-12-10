# Arquitectura

La aplicación es una consola en C# con cuatro capas separadas. Cada capa tiene su carpeta y su espacio de nombres. No comparten responsabilidades.

| Capa | Carpeta | Responsabilidad |
| --- | --- | --- |
| Modelos | `CodigoFuente/SimuladorEntregas/Modelos` | Entidades del dominio y acumuladores |
| Servicios | `CodigoFuente/SimuladorEntregas/Servicios` | Generación, simulación y validación |
| Mediciones | `CodigoFuente/SimuladorEntregas/Mediciones` | Tiempo de cómputo, estadísticas, entorno y CSV |
| Informes | `CodigoFuente/SimuladorEntregas/Informes` | Menú, formato y protección de los CSV |
| Pruebas | `Pruebas/SimuladorEntregas.Pruebas` | xUnit sobre el proyecto de consola; no forman parte de la ejecución |

`Program.cs`, en la clase `Programa`, es el punto de entrada. Si el primer argumento es `--medir`, llama a `AplicacionDeMedicion.Ejecutar`. En caso contrario crea `MenuConsola` con la entrada y la salida de la consola.

El modelo de una entrega está en `Modelos`: `Tramo`, `Escenario` y `ResultadoEntrega`. `Servicios/GeneradorEscenarios` crea los escenarios a partir de una semilla y del identificador de cada simulación. Esos escenarios se generan antes de ejecutarlos y sirven tanto para el recorrido secuencial como para el paralelo. Los cálculos de tiempo usan segundos enteros.

`Servicios/SimulacionSecuencial` recorre una lista ya creada, de principio a fin. `Servicios/SimulacionParalela` reparte esa misma lista por entregas completas mediante `Parallel.For`. Ninguna de las dos genera escenarios ni vuelve a calcular el tráfico: ambas usan `Escenario.CalcularResultado` y `AcumuladorResultados.Agregar`.

`AcumuladorResultados` suma conteos y segundos en un `long`, y guarda el mínimo y el máximo. Cada trabajador paralelo tiene su propio acumulador. Al cerrar su partición, lo incorpora al acumulador global con `Combinar`, dentro de un `lock` que solo cubre esa unión. `ResultadoSimulacion` calcula el promedio y los porcentajes una sola vez, cuando el recorrido ya terminó. Una entrega de hasta 1800 segundos es rápida. Una entrega superior a 2700 segundos es demorada.

`Servicios/ValidadorResultados` compara los nueve indicadores numéricos de dos resultados. `DiferenciaResultado` guarda el nombre y los dos valores originales, y `ResultadoValidacion` informa si coinciden a partir de la lista de diferencias. La lista que recibe cada simulación es de solo lectura en la interfaz, pero no debe modificarse mientras dura el recorrido.

`Mediciones/MedidorRendimiento` cronometra solo la llamada a `Ejecutar`, con `Stopwatch.Elapsed.TotalMilliseconds`. La generación de escenarios, el calentamiento, la validación y el cálculo de estadísticas quedan fuera del intervalo. `ValidadorResultados` compara cada ejecución con el resultado secuencial de referencia de la misma lista. `EstadisticasMedicion` resume las repeticiones; la mediana es la medida de comparación. El speedup, la eficiencia nominal y la reducción porcentual se calculan con esas medianas. El grado máximo no se interpreta como hilos ni núcleos realmente usados.

`Informes` presenta y coordina. No vuelve a implementar los algoritmos ni las fórmulas. `MenuConsola` lee por `TextReader` y escribe por `TextWriter`, en un ciclo, sin `Console.Clear` ni `Console.ReadKey`. `EjecutorDeSimulacion` genera una lista y ejecuta las dos simulaciones sobre ella; el cronómetro cubre solo `Ejecutar`. `FormateadorResultados` convierte indicadores, duraciones y barras a texto. `InformeSimulacion`, `InformeRendimiento` e `InformeModelo` arman cada vista. Una corrida del menú muestra tiempos individuales y lo dice; el speedup oficial sigue siendo el de las cinco repeticiones.

`ProtectorDeResultados` resuelve las rutas contra el directorio de trabajo e impide escribir en `Documentacion/Resultados` y en una carpeta que ya tenga CSV de resultados. `AplicacionDeMedicion` atiende `--medir`, rechaza el destino antes de medir y guarda en una subcarpeta nueva. `EscritorResultadosCsv` abre cada archivo con `FileMode.CreateNew` y después escribe el contenido. Una `IOException` de esa apertura, si el archivo ya existe, se informa como colisión y no lo reemplaza. `UnauthorizedAccessException` no deriva de `IOException`: un fallo de permisos, en la resolución de la ruta o en la exportación, se captura aparte, se explica en la consola y la aplicación sigue. Si el contenido falla después de abrir el archivo, ese archivo puede quedar incompleto y no se borra. `Program.cs` solo distingue el menú del argumento `--medir`.

`InformacionEntorno.EjecutarProceso` lee la salida estándar y la de error a la vez. Si el proceso auxiliar supera el tiempo máximo, se termina y el dato queda no disponible. Antes, la lectura síncrona de stdout ocurría antes de `WaitForExit`, así que ese límite no se evaluaba mientras el proceso seguía abierto y stderr podía llenar el búfer.

`MedidorRendimiento` admite un delegado opcional para que una prueba sustituya el resultado de una ejecución. La aplicación lo deja en nulo. Si la validación falla en el calentamiento o en una repetición medida, ese tamaño no agrega filas de speedup, eficiencia ni reducción.

`EscritorResultadosCsv` escribe semilla y repeticiones una sola vez en las exportaciones nuevas. Un nulo de una diferencia se escribe `nulo`, porque `Convert.ToString` con cultura devuelve cadena vacía y el operador `??` no lo detectaba. Los campos con retorno de carro se citan, igual que los que tienen coma, comilla o salto de línea. Los CSV del 9 de diciembre de 2026 no se regeneran.

Los CSV del 9 de diciembre de 2026 permanecen en `Documentacion/Resultados`. Las ejecuciones posteriores van a `Documentacion/Resultados/ejecuciones`. La bitácora está en `Documentacion/BitacoraDesarrollo.md`. El plan de pruebas está en `Documentacion/PlanDePruebas.md`. El análisis de esas mediciones está en `Documentacion/AnalisisDeResultados.md`.

## Responsabilidades reales

### Modelos

`Tramo` define los segundos base y convierte un entero de tráfico en el tiempo entero del tramo. `Escenario` guarda los tres tramos y `CalcularResultado` devuelve un `ResultadoEntrega`. `ResultadoEntrega` transporta el tiempo total. `AcumuladorResultados` guarda cantidad, suma, mínimo, máximo y los dos conteos de clasificación. `ResultadoSimulacion` recibe esos totales y calcula promedio y porcentajes. `ResultadoValidacion` y `DiferenciaResultado` pertenecen al resultado de la comparación, no al cálculo de una entrega.

### Servicios

`GeneradorEscenarios` deriva una semilla de 64 bits a partir de la semilla y del identificador, y construye un `Random` propio en cada llamada. `SimulacionSecuencial` y `SimulacionParalela` solo consumen escenarios. `ValidadorResultados` compara dos `ResultadoSimulacion`. Ningún servicio cronometra ni escribe CSV.

### Mediciones

`ConfiguracionMedicion` describe la versión secuencial o un grado máximo. `CrearPlan` arma la secuencia, los grados 1, 2, 4 y 8 cuando el equipo tiene al menos ocho procesadores lógicos, el valor de `Environment.ProcessorCount` si todavía no está en esa lista, y el grado -1. `MedidorRendimiento` genera, calienta, rota el orden por posición y cronometra. `EstadisticasMedicion` resume las cinco muestras. `ResultadoMedicion` calcula speedup, eficiencia nominal y reducción. `InformacionEntorno` describe el equipo. `EscritorResultadosCsv` escribe los archivos.

### Informes

`MenuConsola` presenta las opciones y pide semilla y grado. `EjecutorDeSimulacion` comparte una lista entre las dos simulaciones. `FormateadorResultados` produce texto. `InformeSimulacion`, `InformeRendimiento` e `InformeModelo` componen cada vista. `ProtectorDeResultados` decide si el destino es admisible. `AplicacionDeMedicion` conecta `--medir` con el medidor, el protector y el escritor. `ParametrosDeConsola` guarda 2026, el grado -1, el tope de interfaz 1000000 y los tres tamaños oficiales.

### Pruebas

Las pruebas llaman a las clases públicas y a los miembros internos visibles para el ensamblado de pruebas. No inician `Programa.Main`. Sustituyen el cuerpo medido solo cuando pasan un delegado a `MedidorRendimiento`; la aplicación deja ese delegado en nulo. La lista instrumentada cuenta accesos en pruebas de concurrencia. Ese conteo no pertenece al simulador y no prueba la ausencia de carreras.

## Diagrama general

```mermaid
flowchart TD
    Programa["Programa.Main"]
    Menu["MenuConsola"]
    Aplicacion["AplicacionDeMedicion"]
    Ejecutor["EjecutorDeSimulacion"]
    Generador["GeneradorEscenarios"]
    Secuencial["SimulacionSecuencial"]
    Paralela["SimulacionParalela"]
    Validador["ValidadorResultados"]
    Medidor["MedidorRendimiento"]
    Protector["ProtectorDeResultados"]
    Escritor["EscritorResultadosCsv"]
    Informes["InformeSimulacion, InformeRendimiento e InformeModelo"]

    Programa --> Menu
    Programa --> Aplicacion
    Menu --> Ejecutor
    Menu --> Medidor
    Menu --> Informes
    Aplicacion --> Medidor
    Aplicacion --> Protector
    Aplicacion --> Escritor
    Aplicacion --> Informes
    Ejecutor --> Generador
    Ejecutor --> Secuencial
    Ejecutor --> Paralela
    Ejecutor --> Validador
    Medidor --> Generador
    Medidor --> Secuencial
    Medidor --> Paralela
    Medidor --> Validador
```

## Flujo de una simulación

```mermaid
flowchart TD
    Entrada["Cantidad, semilla y grado"]
    Lista["GeneradorEscenarios.GenerarTodos"]
    Sec["SimulacionSecuencial.Ejecutar"]
    Par["SimulacionParalela.Ejecutar"]
    Comp["ValidadorResultados.Comparar"]
    Vista["InformeSimulacion.Escribir"]

    Entrada --> Lista
    Lista --> Sec
    Lista --> Par
    Sec --> Comp
    Par --> Comp
    Comp --> Vista
```

La misma lista llega a los dos recorridos. El cronómetro de la demostración empieza y termina en cada `Ejecutar`.

## Procesamiento secuencial

```mermaid
flowchart TD
    Lista["Lista de escenarios"]
    Acum["Un AcumuladorResultados"]
    Paso["Para cada escenario: CalcularResultado y Agregar"]
    Fin["CrearResultado"]

    Lista --> Acum --> Paso --> Fin
```

## Procesamiento paralelo

```mermaid
flowchart TD
    Lista["Lista de escenarios"]
    Opciones["ParallelOptions con el grado máximo"]
    For["Parallel.For de 0 a Count"]
    Local["localInit: acumulador local"]
    Cuerpo["Cuerpo: leer escenarios en el índice y Agregar"]
    Cierre["localFinally: lock y Combinar"]
    Global["Acumulador global"]
    Fin["CrearResultado"]

    Lista --> For
    Opciones --> For
    For --> Local --> Cuerpo --> Cierre --> Global --> Fin
```

## Reducción de acumuladores

```mermaid
flowchart TD
    Local["Acumulador local"]
    Suma["Sumar cantidad, suma y conteos"]
    Extremos["Quedarse con el menor mínimo y el mayor máximo"]
    Global["Acumulador global"]
    Ratios["ResultadoSimulacion calcula promedio y porcentajes"]

    Local --> Suma --> Global
    Local --> Extremos --> Global
    Global --> Ratios
```

`Combinar` no promedia promedios. Si una parte no tiene mínimo o máximo, se conserva el de la otra.

## Experimento de rendimiento

```mermaid
flowchart TD
    Plan["ConfiguracionMedicion.CrearPlan"]
    Tam["Para cada tamaño oficial"]
    Gen["Generar la lista una vez"]
    Cal["Calentar cada configuración y validar"]
    Rondas["Cinco rondas en orden cíclico por posición"]
    Reloj["Stopwatch solo alrededor de Ejecutar"]
    Stats["Mediana, mínimo, máximo y promedio"]
    Comp["Speedup, eficiencia nominal y reducción"]
    Csv["EscritorResultadosCsv en un destino admitido"]

    Plan --> Tam --> Gen --> Cal --> Rondas --> Reloj --> Stats --> Comp --> Csv
```

El destino histórico `Documentacion/Resultados` no entra en este flujo: `ProtectorDeResultados` lo rechaza antes de medir.
