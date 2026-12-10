# Manual de usuario

## Requisitos

- SDK de .NET 10. El proyecto declara el destino `net10.0`.
- Una terminal en la raíz del repositorio, donde está `SimuladorEntregas.slnx`.
- Para el experimento, la compilación Release. El depurador no debe estar adjunto si se quiere repetir las condiciones del registro histórico. Repetirlo no es necesario para consultar los CSV ya publicados.

## Inicio

```console
dotnet restore
dotnet build -c Release
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build
```

La consola usa UTF-8. El menú permanece abierto hasta que se elige salir o se cierra la entrada.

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
```

Una línea que no es 0, 1, 2, 3, 4, 5 ni 6 muestra `Opción no reconocida. Escriba un número del menú.` y vuelve a pintar el menú.

## Semilla

Después de elegir 1, 2, 3 o 4, el programa pide:

```text
Semilla (Enter para usar 2026):
```

Enter deja la semilla en 2026. Cualquier entero que quepa en `int` es válido, incluidos 0, los negativos, `int.MinValue` e `int.MaxValue`. Un texto que no es un entero muestra `La semilla debe ser un número entero.` y vuelve a preguntar. La misma semilla y el mismo identificador de entrega reproducen el mismo escenario. Otra semilla no garantiza escenarios distintos.

## Grado máximo

A continuación lista los grados paralelos de `ConfiguracionMedicion.CrearPlan`, sin la opción secuencial. En un equipo con 12 procesadores lógicos la lista es grado 1, 2, 4, 8, 12 y -1. El texto avisa que el grado máximo no representa necesariamente la cantidad efectiva de hilos.

Enter selecciona -1, el valor predeterminado de .NET. Un número de la lista selecciona ese grado. Otra entrada muestra `Esa opción de grado no es válida. Elija un número de la lista o pulse Enter.`

## Simulación personalizada

La opción 4 pide la cantidad. Debe ser un entero de 1 a 1000000. Ese máximo pertenece a la interfaz.

| Entrada | Respuesta |
| --- | --- |
| Vacía | `La cantidad no puede estar vacía.` |
| Texto no entero | `La cantidad contiene caracteres que no forman un número entero.` |
| Negativa | `La cantidad no puede ser negativa.` |
| Cero | `La cantidad no puede ser cero.` |
| Mayor que 1000000 | Informa que supera el límite de la interfaz |

Después pide semilla y grado, igual que las opciones 1, 2 y 3.

## Indicadores

El informe separa el resultado de las entregas del tiempo de cómputo.

- Cantidad de entregas.
- Suma total de segundos, también expresada en horas y minutos de tiempo simulado. Esa suma no es un reloj de 24 horas ni el tiempo que tardó el programa.
- Tiempo mínimo y máximo de una entrega.
- Entregas de hasta 30 minutos: tiempo menor o igual a 1800 segundos.
- Entregas superiores a 45 minutos: tiempo mayor que 2700 segundos. 2700 no entra.
- Promedio y porcentajes, calculados sobre los totales.
- Comparación de los nueve indicadores entre la versión secuencial y la paralela.
- Tiempo de una sola ejecución de cada versión, con speedup y reducción de esa corrida.

La línea de tiempo indica que es una medición individual de demostración y que no es la mediana del experimento de cinco repeticiones. En las cuatro demostraciones históricas, la ejecución paralela tardó más que la secuencial. Eso no invalida los indicadores: la validación puede aprobar aunque el speedup de esa corrida sea menor que 1.

## Validación

Si los nueve indicadores coinciden, el informe lo dice. Si alguno difiere, lista cada diferencia con el valor secuencial y el paralelo. Un fallo de validación en el experimento impide publicar speedup, eficiencia y reducción de ese tamaño. En una simulación del menú, los tiempos individuales se muestran y la comparación de indicadores queda explícita.

## Experimento de rendimiento

La opción 5 explica los tres tamaños, las cinco repeticiones, el calentamiento, la validación y la rotación. Pide:

```text
Escriba S para iniciar el experimento, u otra línea para volver al menú:
```

S, en mayúscula o minúscula, inicia el experimento. Cualquier otra línea muestra `Experimento cancelado. Se vuelve al menú.` Los CSV quedan en una subcarpeta nueva de `Documentacion/Resultados/ejecuciones`.

Desde la terminal, sin abrir el menú:

```console
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build -- --medir
dotnet run -c Release --project CodigoFuente/SimuladorEntregas --no-build -- --medir CarpetaDestino
```

`CarpetaDestino` representa una carpeta libre. No es un nombre obligatorio.

## Exportación CSV

Una ejecución completa escribe `mediciones.csv` y `entorno.csv`. Si alguna validación falla, también escribe `fallos-validacion.csv`. Los números usan cultura invariante. Un valor nulo de una diferencia se escribe `nulo`. Un campo con coma, comilla, salto de línea o retorno de carro se encierra entre comillas.

Cada archivo se crea en exclusiva. Si el nombre ya existe, no se reemplaza. Si la escritura se interrumpe después de crear el archivo, el archivo puede quedar incompleto y no se borra.

## Protección de los resultados históricos

`Documentacion/Resultados/mediciones.csv` y `entorno.csv` son el experimento del 9 de diciembre de 2026. El programa rechaza, antes de medir:

- esa carpeta, en cualquier forma de ruta que resuelva al mismo directorio;
- una carpeta que ya contenga `mediciones.csv`, `entorno.csv` o `fallos-validacion.csv`;
- un destino que es un archivo;
- una ruta con caracteres no válidos.

No conviene pasar `Documentacion/Resultados` a `--medir`. Aunque el protector lo rechaza, no es un destino de mediciones nuevas. Para una ejecución nueva, omita la carpeta o elija una carpeta vacía que no contenga esos CSV.

## Entrada cerrada y salida

Si la entrada se cierra, por ejemplo con fin de archivo, el programa escribe `Se cerró el flujo de entrada. La aplicación termina.` La opción 0 escribe `Hasta luego.` y regresa al sistema.
