using ListaGenericaApp.Models;
using ListaGenericaApp.UI;

namespace ListaGenericaApp.Services;

public class ListaService
{
    public ListaGenerica<int> ListaNumerica { get; } = new();
    public ListaGenerica<string> ListaPalabras { get; } = new();

    public void CargarDatosDePrueba()
    {
        int[] numeros = [10, 25, 7, 42, 3, 88, 16, 55];
        foreach (var n in numeros)
            ListaNumerica.Agregar(n);

        string[] palabras = ["manzana", "banana", "cereza", "dátil", "fresa"];
        foreach (var p in palabras)
            ListaPalabras.Agregar(p);
    }

    // ── Números ─────────────────────────────────────────────

    public void ImprimirNumerica()
    {
        if (ListaNumerica.EstaVacia)
        {
            ConsolaUI.MostrarInfo("La lista numérica está vacía.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  [ ");
        Console.ResetColor();

        var todos = ListaNumerica.ObtenerTodos();
        for (int i = 0; i < todos.Length; i++)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(todos[i]);
            Console.ResetColor();
            if (i < todos.Length - 1)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(" → ");
                Console.ResetColor();
            }
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(" ]");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"\n  Total: {ListaNumerica.Cantidad} elemento(s)");
        Console.ResetColor();
    }

    public bool AgregarNumero(int numero)
    {
        ListaNumerica.Agregar(numero);
        return true;
    }

    public bool EliminarNumero(int numero) => ListaNumerica.Eliminar(numero);

    public void BuscarNumero(int numero)
    {
        int indice = ListaNumerica.BuscarIndice(numero);
        if (indice == -1)
        {
            ConsolaUI.MostrarError($"El número {numero} no se encuentra en la lista.");
        }
        else
        {
            ConsolaUI.MostrarExito($"Número {numero} encontrado en la posición {indice}.");
        }
    }

    // ── Palabras ─────────────────────────────────────────────

    public void ImprimirPalabras()
    {
        if (ListaPalabras.EstaVacia)
        {
            ConsolaUI.MostrarInfo("La lista de palabras está vacía.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  [ ");
        Console.ResetColor();

        var todas = ListaPalabras.ObtenerTodos();
        for (int i = 0; i < todas.Length; i++)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(todas[i]);
            Console.ResetColor();
            if (i < todas.Length - 1)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(" → ");
                Console.ResetColor();
            }
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(" ]");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"\n  Total: {ListaPalabras.Cantidad} elemento(s)");
        Console.ResetColor();
    }

    public bool AgregarPalabra(string palabra)
    {
        ListaPalabras.Agregar(palabra);
        return true;
    }

    public bool EliminarPalabra(string palabra) => ListaPalabras.Eliminar(palabra);

    public void BuscarPalabra(string palabra)
    {
        int indice = ListaPalabras.BuscarIndice(palabra);
        if (indice == -1)
        {
            ConsolaUI.MostrarError($"La palabra '{palabra}' no se encuentra en la lista.");
        }
        else
        {
            ConsolaUI.MostrarExito($"Palabra '{palabra}' encontrada en la posición {indice}.");
        }
    }
}
