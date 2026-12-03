using Programa3.Collections;
using Programa3.Models;

namespace Programa3.Services;

/// <summary>
/// Calcula los parametros de regresion lineal simple (beta0, beta1),
/// coeficientes de correlacion (r, r2) y la proyeccion yk para un xk dado.
/// </summary>
public static class CalculadoraRegresion
{
    private const double ToleranciaCero = 1e-12;

    public static ResultadoRegresion Calcular(ListaEnlazada<ParDatos> pares, double xk)
    {
        ArgumentNullException.ThrowIfNull(pares);

        if (pares.Conteo < 2)
        {
            throw new InvalidOperationException(
                "Se requieren al menos 2 pares de datos para calcular la regresion lineal.");
        }

        if (double.IsNaN(xk) || double.IsInfinity(xk))
        {
            throw new ArgumentException("El valor de entrada xk debe ser un numero real valido.", nameof(xk));
        }

        int n = pares.Conteo;
        double sumaX = 0.0;
        double sumaY = 0.0;
        double sumaX2 = 0.0;
        double sumaY2 = 0.0;
        double sumaXY = 0.0;

        foreach (var par in pares)
        {
            sumaX += par.X;
            sumaY += par.Y;
            sumaX2 += par.X * par.X;
            sumaY2 += par.Y * par.Y;
            sumaXY += par.X * par.Y;
        }

        double xAvg = sumaX / n;
        double yAvg = sumaY / n;

        double denominadorBeta1 = sumaX2 - (n * xAvg * xAvg);
        if (Math.Abs(denominadorBeta1) < ToleranciaCero)
        {
            throw new InvalidOperationException(
                "No es posible calcular la regresion: todos los valores de x son iguales (denominador cero).");
        }

        double numeradorBeta1 = sumaXY - (n * xAvg * yAvg);
        double beta1 = numeradorBeta1 / denominadorBeta1;
        double beta0 = yAvg - (beta1 * xAvg);

        double sxx = (n * sumaX2) - (sumaX * sumaX);
        double syy = (n * sumaY2) - (sumaY * sumaY);
        double denominadorR = Math.Sqrt(sxx * syy);

        if (Math.Abs(denominadorR) < ToleranciaCero)
        {
            throw new InvalidOperationException(
                "No es posible calcular el coeficiente de correlacion: variacion nula en x o en y.");
        }

        double numeradorR = (n * sumaXY) - (sumaX * sumaY);
        double r = numeradorR / denominadorR;
        double r2 = r * r;
        double yk = beta0 + (beta1 * xk);

        return new ResultadoRegresion(
            CantidadPares: n,
            PromedioX: xAvg,
            PromedioY: yAvg,
            Beta0: beta0,
            Beta1: beta1,
            R: r,
            R2: r2,
            Xk: xk,
            Yk: yk
        );
    }
}
