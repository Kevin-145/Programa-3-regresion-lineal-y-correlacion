# Programa 3: Regresión lineal y correlación (PSP1)

Aplicación de consola en C# (.NET 9) que calcula los parámetros de regresión lineal simple (`beta0`, `beta1`), los coeficientes de correlación (`r`, `r2`) y la proyección `yk` para un valor `xk`, almacenando los pares `(x, y)` en una lista enlazada propia reutilizada del Programa 1.

## Estructura del proyecto

- `src/`: código fuente en C# (.NET 9), sin dependencias externas ni proyectos de pruebas automatizadas.
- `data/`: archivos de entrada con los 10 pares históricos de la sección 8.3 para los 4 casos de la Tabla 8.2.
- `docs/planeacion/`: estimación de tamaño y tiempo con el método PROBE C.
- `docs/pruebas/`: informe de ejecución de pruebas manuales (Tabla 8.2 y casos de borde).
- `docs/postmortem/`: resumen del plan del proyecto (PPS), registro de defectos y propuestas de mejora (PIP).

## Compilación y ejecución

```powershell
dotnet build src/Programa3.csproj
dotnet run --project src/Programa3.csproj -- data/caso1_proxy_vs_tamano_real.txt 386
```

Si se ejecuta sin argumentos, el programa solicita por consola la ruta del archivo de datos y el valor de `xk` (usando punto decimal).
