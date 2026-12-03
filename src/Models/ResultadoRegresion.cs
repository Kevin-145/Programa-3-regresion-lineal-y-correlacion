namespace Programa3.Models;

/// <summary>
/// Resultado del calculo de regresion lineal y correlacion.
/// </summary>
public sealed record ResultadoRegresion(
    int CantidadPares,
    double PromedioX,
    double PromedioY,
    double Beta0,
    double Beta1,
    double R,
    double R2,
    double Xk,
    double Yk
);
