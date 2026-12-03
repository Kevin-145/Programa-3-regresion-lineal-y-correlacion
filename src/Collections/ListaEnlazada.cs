using System.Collections;

namespace Programa3.Collections;

/// <summary>
/// Nodo interno para la lista enlazada simple.
/// Reutilizado del Programa 1 y adaptado a tipo generico.
/// </summary>
internal sealed class NodoLista<T>
{
    public T Valor { get; }
    public NodoLista<T>? Siguiente { get; set; }

    public NodoLista(T valor)
    {
        Valor = valor;
        Siguiente = null;
    }
}

/// <summary>
/// Lista enlazada simple propia reutilizada del Programa 1.
/// Almacena elementos en orden de insercion sin depender de System.Collections.Generic.List.
/// </summary>
public sealed class ListaEnlazada<T> : IEnumerable<T>
{
    private NodoLista<T>? _cabeza;
    private NodoLista<T>? _cola;

    public int Conteo { get; private set; }

    public void Agregar(T valor)
    {
        var nuevo = new NodoLista<T>(valor);
        if (_cabeza is null)
        {
            _cabeza = nuevo;
            _cola = nuevo;
        }
        else
        {
            _cola!.Siguiente = nuevo;
            _cola = nuevo;
        }

        Conteo++;
    }

    public IEnumerator<T> GetEnumerator()
    {
        var actual = _cabeza;
        while (actual is not null)
        {
            yield return actual.Valor;
            actual = actual.Siguiente;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
