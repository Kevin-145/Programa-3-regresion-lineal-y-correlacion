# Reporte de pruebas (PSP1)

- **Programa:** Programa 3 (Regresión lineal y correlación)
- **Entorno:** .NET 9 (`net9.0`), Windows PowerShell
- **Método de verificación:** Ejecución manual por consola contra los conjuntos de datos de la sección 8.3 y casos de borde (sin xUnit).

## Casos obligatorios de la Tabla 8.2 (`xk = 386`)

Cada caso utiliza los 10 pares históricos de la sección 8.3 almacenados en `data/`.

| Caso | Archivo de entrada | `beta0` esperado | `beta0` obtenido | `beta1` esperado | `beta1` obtenido | `r` esperado | `r` obtenido | `r2` esperado | `r2` obtenido | `yk` esperado | `yk` obtenido | Estado |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1. Proxy estimado vs. Tamaño real A&M | `data/caso1_proxy_vs_tamano_real.txt` | -22.5525 | -22.5525 | 1.7279 | 1.7279 | 0.9545 | 0.9545 | 0.9111 | 0.9111 | 644.429 | 644.429 | Aprobado |
| 2. Proxy estimado vs. Horas reales | `data/caso2_proxy_vs_horas_reales.txt` | -4.0389 | -4.0389 | 0.1681 | 0.1681 | 0.9333 | 0.9333 | 0.8711 | 0.8711 | 60.858 | 60.858 | Aprobado |
| 3. Tamaño A&M planeado vs. Tamaño real A&M | `data/caso3_plan_vs_tamano_real.txt` | -23.9239 | -23.9239 | 1.4310 | 1.4310 | 0.9631 | 0.9631 | 0.9276 | 0.9276 | 528.429 | 528.429 | Aprobado |
| 4. Tamaño A&M planeado vs. Horas reales | `data/caso4_plan_vs_horas_reales.txt` | -4.6037 | -4.6037 | 0.1402 | 0.1402 | 0.9480 | 0.9480 | 0.8988 | 0.8988 | 49.499 | 49.499 | Aprobado |

Comandos ejecutados:

```powershell
dotnet run --project src/Programa3.csproj --no-build -- data/caso1_proxy_vs_tamano_real.txt 386
dotnet run --project src/Programa3.csproj --no-build -- data/caso2_proxy_vs_horas_reales.txt 386
dotnet run --project src/Programa3.csproj --no-build -- data/caso3_plan_vs_tamano_real.txt 386
dotnet run --project src/Programa3.csproj --no-build -- data/caso4_plan_vs_horas_reales.txt 386
```

## Pruebas de casos de borde

| Caso de borde | Entrada de prueba | Resultado esperado | Resultado obtenido | Estado |
| --- | --- | --- | --- | --- |
| Menos de 2 pares | Archivo con 1 par (`100,200`) | Error controlado y código de salida 1 | `Error: Se requieren al menos 2 pares de datos para calcular la regresion lineal.` (Exit 1) | Aprobado |
| Todos los `x` iguales | Archivo con `10,20`, `10,30`, `10,40` | Error controlado por denominador cero y salida 1 | `Error: No es posible calcular la regresion: todos los valores de x son iguales (denominador cero).` (Exit 1) | Aprobado |
| Archivo inexistente | Ruta no existente | Error controlado `FileNotFoundException` y salida 1 | `Error: No se encontro el archivo de datos: ...` (Exit 1) | Aprobado |
| Datos no numéricos | Línea `10,abc` | Error controlado con número de línea y salida 1 | `Error: Dato no numerico o invalido en la linea 1: '10,abc'.` (Exit 1) | Aprobado |
