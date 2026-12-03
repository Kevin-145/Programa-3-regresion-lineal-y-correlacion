using System.Globalization;
using Programa3.Collections;
using Programa3.Models;

namespace Programa3.Services;

/// <summary>
/// Lee pares (x, y) desde un archivo de texto plano usando formato invariante.
/// </summary>
public static class LectorArchivoDatos
{
    private static readonly char[] Separadores = [',', ';', ' ', '\t'];

    public static ListaEnlazada<ParDatos> Leer(string rutaArchivo)
    {
        if (string.IsNullOrWhiteSpace(rutaArchivo))
        {
            throw new ArgumentException("La ruta del archivo no puede estar vacia.", nameof(rutaArchivo));
        }

        if (!File.Exists(rutaArchivo))
        {
            throw new FileNotFoundException($"No se encontro el archivo de datos: {rutaArchivo}", rutaArchivo);
        }

        var lista = new ListaEnlazada<ParDatos>();
        int numeroLinea = 0;

        foreach (string lineaOriginal in File.ReadLines(rutaArchivo))
        {
            numeroLinea++;
            string linea = lineaOriginal.Trim();

            if (string.IsNullOrEmpty(linea) || linea.StartsWith('#'))
            {
                continue;
            }

            string[] partes = linea.Split(Separadores, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length != 2)
            {
                throw new FormatException(
                    $"Formato invalido en la linea {numeroLinea}: se esperaban exactamente 2 valores (x, y).");
            }

            if (!double.TryParse(partes[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double x) ||
                !double.TryParse(partes[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double y) ||
                double.IsNaN(x) || double.IsInfinity(x) ||
                double.IsNaN(y) || double.IsInfinity(y))
            {
                throw new FormatException(
                    $"Dato no numerico o invalido en la linea {numeroLinea}: '{linea}'.");
            }

            lista.Agregar(new ParDatos(x, y));
        }

        return lista;
    }
}
