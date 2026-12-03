# Resumen del plan del proyecto (PPS · PSP1)

- **Nivel del proceso:** PSP1
- **Programa:** Programa 3 (Regresión lineal y correlación)
- **Tiempo total planeado:** 8 h 00 min (480 min)
- **Tiempo acumulado hasta Pruebas:** 6 h 13 min (373 min)

## Resumen de tiempos por fase

| Fase | Planeado (min) | Real (min) | Diferencia (min) |
| --- | --- | --- | --- |
| Planificación | 80 | 80 | 0 |
| Diseño | 50 | 41 | -9 |
| Código | 120 | 103 | -17 |
| Revisión de Código | 45 | 42 | -3 |
| Compilación | 30 | 33 | +3 |
| Pruebas | 95 | 74 | -21 |
| Post-Mortem | 60 | Pendiente por cerrar | [Sumar minutos finales al cerrar cronómetro] |
| **Subtotal hasta Pruebas** | **420** | **373** | **-47** |
| **Total** | **480** | **373 + [Post-Mortem]** | **Pendiente por cerrar** |

## Tamaño del programa (LOC)

- **Base:** 0 LOC
- **Añadidas:** 132 LOC
- **Modificadas:** 0 LOC
- **Eliminadas:** 0 LOC
- **Reusadas:** 27 LOC
- **Totales:** 159 LOC
- **Estándar de conteo:** LOC lógicos en C# (líneas ejecutables y declaraciones; excluye líneas en blanco, comentarios y llaves o paréntesis aislados).

Desglose por archivo en `src/`:

| Archivo | LOC lógicos | Clasificación |
| --- | --- | --- |
| `src/Collections/ListaEnlazada.cs` | 27 | Reusado (Programa 1) |
| `src/Models/ParDatos.cs` | 2 | Añadido |
| `src/Models/ResultadoRegresion.cs` | 11 | Añadido |
| `src/Services/CalculadoraRegresion.cs` | 53 | Añadido |
| `src/Services/LectorArchivoDatos.cs` | 30 | Añadido |
| `src/Program.cs` | 36 | Añadido |
| **Total** | **159** | **132 añadidas + 27 reusadas** |

## Resumen de defectos

- **Defectos inyectados:** 1 en Diseño, 5 en Código (6 en total).
- **Defectos removidos:** 2 en Revisión de Código (26 min de reparación), 2 en Compilación (17 min de reparación), 2 en Pruebas (33 min de reparación).
- **Tiempo total en reparación de defectos:** 76 min.
