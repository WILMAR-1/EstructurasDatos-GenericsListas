namespace ListaGenericaApp.Models;

public class ListaGenerica<T>
{
    private T[] _elementos;
    private int _cantidad;

    public int Cantidad => _cantidad;
    public bool EstaVacia => _cantidad == 0;

    public ListaGenerica(int capacidadInicial = 8)
    {
        _elementos = new T[capacidadInicial];
        _cantidad = 0;
    }

    public void Agregar(T elemento)
    {
        if (_cantidad == _elementos.Length)
            Redimensionar();

        _elementos[_cantidad] = elemento;
        _cantidad++;
    }

    public bool Eliminar(T elemento)
    {
        int indice = BuscarIndice(elemento);
        if (indice == -1)
            return false;

        for (int i = indice; i < _cantidad - 1; i++)
            _elementos[i] = _elementos[i + 1];

        _elementos[_cantidad - 1] = default!;
        _cantidad--;
        return true;
    }

    public bool Contiene(T elemento) => BuscarIndice(elemento) != -1;

    public int BuscarIndice(T elemento)
    {
        for (int i = 0; i < _cantidad; i++)
        {
            if (EqualityComparer<T>.Default.Equals(_elementos[i], elemento))
                return i;
        }
        return -1;
    }

    public T ObtenerEn(int indice)
    {
        if (indice < 0 || indice >= _cantidad)
            throw new IndexOutOfRangeException($"Índice {indice} fuera de rango. Tamaño: {_cantidad}");

        return _elementos[indice];
    }

    public T[] ObtenerTodos()
    {
        T[] copia = new T[_cantidad];
        Array.Copy(_elementos, copia, _cantidad);
        return copia;
    }

    private void Redimensionar()
    {
        T[] nuevo = new T[_elementos.Length * 2];
        Array.Copy(_elementos, nuevo, _cantidad);
        _elementos = nuevo;
    }
}
