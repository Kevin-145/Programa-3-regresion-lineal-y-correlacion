using System.Globalization;
using Programa3.Services;

namespace Programa3;

internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            (string rutaArchivo, double xk) = ObtenerEntradas(args);

            var pares = LectorArchivoDatos.Leer(rutaArchivo);
            var resultado = CalculadoraRegresion.Calcular(pares, xk);

            Console.WriteLine($"Pares leidos: {resultado.CantidadPares}");
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "beta0 = {0:F4}", resultado.Beta0));
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "beta1 = {0:F4}", resultado.Beta1));
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "r     = {0:F4}", resultado.R));
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "r2    = {0:F4}", resultado.R2));
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "xk    = {0:F3}", resultado.Xk));
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "yk    = {0:F3}", resultado.Yk));

            return 0;
        }
        catch (Exception ex) when (ex is FileNotFoundException or FormatException or InvalidOperationException or ArgumentException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static (string RutaArchivo, double Xk) ObtenerEntradas(string[] args)
    {
        string? ruta;
        string? xkTexto;

        if (args.Length >= 2)
        {
            ruta = args[0];
            xkTexto = args[1];
        }
        else
        {
            Console.Write("Ruta del archivo de datos: ");
            ruta = Console.ReadLine();

            Console.Write("Valor de xk: ");
            xkTexto = Console.ReadLine();
        }

        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new ArgumentException("Debe proporcionar la ruta del archivo de datos.");
        }

        if (!double.TryParse(xkTexto?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double xk))
        {
            throw new ArgumentException("El valor de xk debe ser un numero real valido (use punto decimal).");
        }

        return (ruta.Trim(), xk);
    }
}
