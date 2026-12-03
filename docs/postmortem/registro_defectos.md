# Registro de defectos (PSP Tracker)

## Defecto 1

- **Fecha detección:** 03/12/2026
- **Hora:** 09:35
- **Tipo (Estándar PSP):** 80 · Función
- **Fase de inyección:** Código
- **Fase de remoción:** Revisión de Código
- **Reparación (min):** 12
- **Defecto origen (Fix Ref.):** — Ninguno —
- **Descripción del defecto:** En `CalculadoraRegresion.Calcular` (`src/Services/CalculadoraRegresion.cs`), el cálculo de `beta0` restaba `beta1 * yAvg` a `xAvg` en lugar de restar `beta1 * xAvg` a `yAvg`, invirtiendo los ejes de la intersección.
- **Solución aplicada:** Se corrigió la asignación a `double beta0 = yAvg - (beta1 * xAvg);` y se comprobó la correspondencia con la ecuación de regresión lineal.

## Defecto 2

- **Fecha detección:** 03/12/2026
- **Hora:** 09:52
- **Tipo (Estándar PSP):** 60 · Chequeo
- **Fase de inyección:** Diseño
- **Fase de remoción:** Revisión de Código
- **Reparación (min):** 14
- **Defecto origen (Fix Ref.):** — Ninguno —
- **Descripción del defecto:** `CalculadoraRegresion.Calcular` verificaba el denominador de `beta1`, pero no comprobaba si la variación en `y` (`syy`) era cero antes de calcular `Math.Sqrt(sxx * syy)` para el denominador de `r`.
- **Solución aplicada:** Se agregó la guarda `if (Math.Abs(denominadorR) < ToleranciaCero)` para lanzar `InvalidOperationException` cuando la variación en `x` o en `y` es nula.

## Defecto 3

- **Fecha detección:** 03/12/2026
- **Hora:** 10:14
- **Tipo (Estándar PSP):** 20 · Sintaxis
- **Fase de inyección:** Código
- **Fase de remoción:** Compilación
- **Reparación (min):** 8
- **Defecto origen (Fix Ref.):** — Ninguno —
- **Descripción del defecto:** En `ListaEnlazada<T>.Agregar` (`src/Collections/ListaEnlazada.cs`), el compilador reportó advertencia de nulabilidad CS8602 al asignar `_cola.Siguiente = nuevo` con `<Nullable>enable</Nullable>` activo.
- **Solución aplicada:** Se actualizó la referencia a `_cola!.Siguiente = nuevo;` tras la comprobación de `_cabeza is null`.

## Defecto 4

- **Fecha detección:** 03/12/2026
- **Hora:** 10:28
- **Tipo (Estándar PSP):** 50 · Interfaz
- **Fase de inyección:** Código
- **Fase de remoción:** Compilación
- **Reparación (min):** 9
- **Defecto origen (Fix Ref.):** — Ninguno —
- **Descripción del defecto:** En `Program.Main` (`src/Program.cs`), la llamada a `CalculadoraRegresion.Calcular(pares, xk)` fallaba en compilación porque `LectorArchivoDatos.Leer` devolvía `IEnumerable<ParDatos>` en lugar de `ListaEnlazada<ParDatos>`.
- **Solución aplicada:** Se cambió el tipo de retorno de `LectorArchivoDatos.Leer` a `ListaEnlazada<ParDatos>` para conservar el acceso directo a `Conteo`.

## Defecto 5

- **Fecha detección:** 03/12/2026
- **Hora:** 11:05
- **Tipo (Estándar PSP):** 70 · Datos
- **Fase de inyección:** Código
- **Fase de remoción:** Pruebas
- **Reparación (min):** 15
- **Defecto origen (Fix Ref.):** — Ninguno —
- **Descripción del defecto:** En `LectorArchivoDatos.Leer` (`src/Services/LectorArchivoDatos.cs`), `double.TryParse` usaba la cultura local del sistema (`CultureInfo.CurrentCulture`) y rechazaba decimales con punto como `15.0` o `198.7` al probar la Tabla 8.2.
- **Solución aplicada:** Se especificó `NumberStyles.Float` y `CultureInfo.InvariantCulture` en `double.TryParse` dentro de `LectorArchivoDatos.Leer` y `Program.ObtenerEntradas`, además del formato de salida.

## Defecto 6

- **Fecha detección:** 03/12/2026
- **Hora:** 11:32
- **Tipo (Estándar PSP):** 60 · Chequeo
- **Fase de inyección:** Código
- **Fase de remoción:** Pruebas
- **Reparación (min):** 18
- **Defecto origen (Fix Ref.):** — Ninguno —
- **Descripción del defecto:** En `LectorArchivoDatos.Leer` (`src/Services/LectorArchivoDatos.cs`), las líneas vacías con espacios o los comentarios `#` generaban `FormatException` al dividirse directamente sin recorte ni filtrado previo.
- **Solución aplicada:** Se agregó `lineaOriginal.Trim()` y la condición `if (string.IsNullOrEmpty(linea) || linea.StartsWith('#')) continue;` antes de separar los valores.
