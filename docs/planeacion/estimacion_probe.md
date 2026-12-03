# Planeación y estimación PROBE C (PSP1)

- **Nivel del proceso:** PSP1
- **Programa:** Programa 3 (Regresión lineal y correlación)
- **Lenguaje:** C# (.NET 9)
- **Tiempo total planeado:** 8 h 00 min (480 min)

## Selección del método PROBE

En PSP1 la estimación de tamaño parte de los datos históricos propios. Como este proyecto solo cuenta con dos programas previos (Programa 1 y Programa 2), no se cumple el mínimo de 3 puntos históricos requeridos para aplicar regresión lineal en PROBE A o PROBE B. Por esa razón se utiliza el **método PROBE C**, basado en el promedio histórico de la relación entre tamaño real y planeado.

## Estimación conceptual de tamaño (LOC lógicos)

El Programa 3 reutiliza la lista enlazada del Programa 1 adaptándola a pares `(x, y)` e incorpora lectura de archivos con formato invariante, validaciones de bordes y el cálculo de regresión lineal y correlación.

| Módulo / Componente | Tipo | LOC estimados |
| --- | --- | --- |
| `ListaEnlazada<T>` (de Programa 1) | Reusado | 27 |
| `ParDatos` y `ResultadoRegresion` | Nuevo | 15 |
| `LectorArchivoDatos` | Nuevo | 30 |
| `CalculadoraRegresion` | Nuevo | 50 |
| `Program` (CLI y validaciones de entrada) | Nuevo | 35 |
| **Total estimado añadido y modificado (A&M)** | **Nuevo** | **130** |
| **Total estimado del programa** | **Reusado + Nuevo** | **157** |

Con el factor histórico de ajuste PROBE C calculado sobre los Programas 1 y 2 (razón promedio real/planeado cercana a `1.02`), el tamaño proyectado se mantiene en torno a 133 LOC añadidos y modificados.

## Plan de tiempos por fase

| Fase | Tiempo planeado (min) | Tiempo real registrado (min) | Estado |
| --- | --- | --- | --- |
| Planificación | 80 | 80 | Cerrada |
| Diseño | 50 | 41 | Cerrada |
| Código | 120 | 103 | Cerrada |
| Revisión de Código | 45 | 42 | Cerrada |
| Compilación | 30 | 33 | Cerrada |
| Pruebas | 95 | 74 | Cerrada |
| Post-Mortem | 60 | Pendiente por cerrar | En curso |
| **Total hasta Pruebas** | **420** | **373 (6 h 13 min)** | **En curso** |
| **Total del proyecto** | **480 (8 h 00 min)** | **373 + Post-Mortem** | **Pendiente por cerrar** |
