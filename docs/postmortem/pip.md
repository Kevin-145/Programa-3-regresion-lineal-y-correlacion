# Propuestas de mejora del proceso (PIP · PSP Tracker)

## PIP 1

- **PROBLEMA OBSERVADO:** En la fase de Pruebas se invirtieron 33 min en corregir defectos de lectura e interpretación de datos (`CultureInfo.InvariantCulture` y líneas con comentarios o espacios) que pudieron detectarse antes de compilar.
- **PROPUESTA:** Incorporar en la lista de chequeo de Revisión de Código un punto fijo para validar `CultureInfo.InvariantCulture` en todo `TryParse` y `string.Format`, junto con el manejo de líneas vacías o comentarios al leer archivos.
- **NOTAS:** Reduciría los defectos de tipo `70 · Datos` y `60 · Chequeo` en Pruebas, donde el costo de reparación fue el más alto del proyecto (15 a 18 min por defecto).

## PIP 2

- **PROBLEMA OBSERVADO:** El cálculo de `beta0` presentó una inversión de variables (`xAvg` y `yAvg`) inyectada en Código, y la guarda de variación nula en `y` faltó desde Diseño.
- **PROPUESTA:** Incluir en la plantilla de Diseño de métodos numéricos las ecuaciones exactas con nombres de variables explícitos y una tabla previa de condiciones de denominador cero antes de pasar a Código.
- **NOTAS:** Evitaría defectos de tipo `80 · Función` y `60 · Chequeo` detectados recién en Revisión de Código (26 min combinados).

## PIP 3

- **PROBLEMA OBSERVADO:** Se registraron dos defectos en Compilación (17 min en total) por desajuste de tipos entre `LectorArchivoDatos.Leer` y `CalculadoraRegresion.Calcular`, y por advertencias de nulabilidad en `ListaEnlazada<T>`.
- **PROPUESTA:** Definir las firmas públicas de entrada y salida de cada clase en la fase de Diseño y revisar la nulabilidad en la primera pasada de Revisión de Código.
- **NOTAS:** La fase de Compilación superó el tiempo planeado (33 min reales frente a 30 min planeados); alinear firmas antes de compilar mantendría esa fase dentro del presupuesto.
