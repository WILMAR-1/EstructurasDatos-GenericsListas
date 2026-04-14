using ListaGenericaApp.Services;
using ListaGenericaApp.UI;

namespace ListaGenericaApp;

class Program
{
    private static readonly ListaService _servicio = new();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        _servicio.CargarDatosDePrueba();

        bool ejecutando = true;

        while (ejecutando)
        {
            MostrarMenuPrincipal();
            var opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1":
                    MenuNumerica();
                    break;
                case "2":
                    MenuPalabras();
                    break;
                case "0":
                    ejecutando = false;
                    Despedida();
                    break;
                default:
                    ConsolaUI.MostrarError("Opción no válida.");
                    ConsolaUI.Pausar();
                    break;
            }
        }
    }

    static void MostrarMenuPrincipal()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("LISTA GENÉRICA - TDS-010");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  Números: {_servicio.ListaNumerica.Cantidad} | Palabras: {_servicio.ListaPalabras.Cantidad}\n");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  [1] Lista Numérica  (int)");
        Console.WriteLine("  [2] Lista de Palabras  (string)");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  [0] Salir");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("\n  ➤ Selecciona una opción: ");
        Console.ResetColor();
    }

    #region LISTA NUMÉRICA

    static void MenuNumerica()
    {
        bool enMenu = true;

        while (enMenu)
        {
            ConsolaUI.LimpiarPantalla();
            ConsolaUI.MostrarTitulo("LISTA NUMÉRICA (int)");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  Elementos: {_servicio.ListaNumerica.Cantidad}\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  [1] Ver lista");
            Console.WriteLine("  [2] Agregar número");
            Console.WriteLine("  [3] Eliminar número");
            Console.WriteLine("  [4] Buscar número");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  [0] Volver al menú principal");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\n  ➤ Selecciona una opción: ");
            Console.ResetColor();

            var opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1":
                    VerNumerica();
                    break;
                case "2":
                    AgregarNumero();
                    break;
                case "3":
                    EliminarNumero();
                    break;
                case "4":
                    BuscarNumero();
                    break;
                case "0":
                    enMenu = false;
                    break;
                default:
                    ConsolaUI.MostrarError("Opción no válida.");
                    ConsolaUI.Pausar();
                    break;
            }
        }
    }

    static void VerNumerica()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("LISTA NUMÉRICA");
        _servicio.ImprimirNumerica();
        ConsolaUI.Pausar();
    }

    static void AgregarNumero()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("AGREGAR NÚMERO");
        ConsolaUI.MostrarInfo("(Presiona ESC para cancelar)\n");

        var entrada = ConsolaUI.LeerCampo("Número entero");
        if (entrada == null) { ConsolaUI.MostrarCancelado(); return; }

        if (!int.TryParse(entrada, out int numero))
        {
            ConsolaUI.MostrarError("Debes ingresar un número entero válido.");
            ConsolaUI.Pausar();
            return;
        }

        _servicio.AgregarNumero(numero);
        Console.WriteLine();
        ConsolaUI.MostrarExito($"Número {numero} agregado a la lista.");
        ConsolaUI.Pausar();
    }

    static void EliminarNumero()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("ELIMINAR NÚMERO");
        ConsolaUI.MostrarInfo("(Presiona ESC para cancelar)\n");

        _servicio.ImprimirNumerica();
        Console.WriteLine();

        var entrada = ConsolaUI.LeerCampo("Número a eliminar");
        if (entrada == null) { ConsolaUI.MostrarCancelado(); return; }

        if (!int.TryParse(entrada, out int numero))
        {
            ConsolaUI.MostrarError("Debes ingresar un número entero válido.");
            ConsolaUI.Pausar();
            return;
        }

        Console.WriteLine();
        if (_servicio.EliminarNumero(numero))
            ConsolaUI.MostrarExito($"Número {numero} eliminado de la lista.");
        else
            ConsolaUI.MostrarError($"El número {numero} no se encontró en la lista.");

        ConsolaUI.Pausar();
    }

    static void BuscarNumero()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("BUSCAR NÚMERO");
        ConsolaUI.MostrarInfo("(Presiona ESC para cancelar)\n");

        var entrada = ConsolaUI.LeerCampo("Número a buscar");
        if (entrada == null) { ConsolaUI.MostrarCancelado(); return; }

        if (!int.TryParse(entrada, out int numero))
        {
            ConsolaUI.MostrarError("Debes ingresar un número entero válido.");
            ConsolaUI.Pausar();
            return;
        }

        Console.WriteLine();
        _servicio.BuscarNumero(numero);
        ConsolaUI.Pausar();
    }

    #endregion

    #region LISTA DE PALABRAS

    static void MenuPalabras()
    {
        bool enMenu = true;

        while (enMenu)
        {
            ConsolaUI.LimpiarPantalla();
            ConsolaUI.MostrarTitulo("LISTA DE PALABRAS (string)");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  Elementos: {_servicio.ListaPalabras.Cantidad}\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  [1] Ver lista");
            Console.WriteLine("  [2] Agregar palabra");
            Console.WriteLine("  [3] Eliminar palabra");
            Console.WriteLine("  [4] Buscar palabra");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  [0] Volver al menú principal");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\n  ➤ Selecciona una opción: ");
            Console.ResetColor();

            var opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1":
                    VerPalabras();
                    break;
                case "2":
                    AgregarPalabra();
                    break;
                case "3":
                    EliminarPalabra();
                    break;
                case "4":
                    BuscarPalabra();
                    break;
                case "0":
                    enMenu = false;
                    break;
                default:
                    ConsolaUI.MostrarError("Opción no válida.");
                    ConsolaUI.Pausar();
                    break;
            }
        }
    }

    static void VerPalabras()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("LISTA DE PALABRAS");
        _servicio.ImprimirPalabras();
        ConsolaUI.Pausar();
    }

    static void AgregarPalabra()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("AGREGAR PALABRA");
        ConsolaUI.MostrarInfo("(Presiona ESC para cancelar)\n");

        var palabra = ConsolaUI.LeerCampo("Palabra");
        if (palabra == null) { ConsolaUI.MostrarCancelado(); return; }

        if (string.IsNullOrWhiteSpace(palabra))
        {
            ConsolaUI.MostrarError("Debes ingresar una palabra válida.");
            ConsolaUI.Pausar();
            return;
        }

        _servicio.AgregarPalabra(palabra);
        Console.WriteLine();
        ConsolaUI.MostrarExito($"Palabra '{palabra}' agregada a la lista.");
        ConsolaUI.Pausar();
    }

    static void EliminarPalabra()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("ELIMINAR PALABRA");
        ConsolaUI.MostrarInfo("(Presiona ESC para cancelar)\n");

        _servicio.ImprimirPalabras();
        Console.WriteLine();

        var palabra = ConsolaUI.LeerCampo("Palabra a eliminar");
        if (palabra == null) { ConsolaUI.MostrarCancelado(); return; }

        if (string.IsNullOrWhiteSpace(palabra))
        {
            ConsolaUI.MostrarError("Debes ingresar una palabra válida.");
            ConsolaUI.Pausar();
            return;
        }

        Console.WriteLine();
        if (_servicio.EliminarPalabra(palabra))
            ConsolaUI.MostrarExito($"Palabra '{palabra}' eliminada de la lista.");
        else
            ConsolaUI.MostrarError($"La palabra '{palabra}' no se encontró en la lista.");

        ConsolaUI.Pausar();
    }

    static void BuscarPalabra()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("BUSCAR PALABRA");
        ConsolaUI.MostrarInfo("(Presiona ESC para cancelar)\n");

        var palabra = ConsolaUI.LeerCampo("Palabra a buscar");
        if (palabra == null) { ConsolaUI.MostrarCancelado(); return; }

        if (string.IsNullOrWhiteSpace(palabra))
        {
            ConsolaUI.MostrarError("Debes ingresar una palabra válida.");
            ConsolaUI.Pausar();
            return;
        }

        Console.WriteLine();
        _servicio.BuscarPalabra(palabra);
        ConsolaUI.Pausar();
    }

    #endregion

    static void Despedida()
    {
        ConsolaUI.LimpiarPantalla();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n  ╔═══════════════════════════════════════╗");
        Console.WriteLine("  ║    ¡Gracias por usar la aplicación!   ║");
        Console.WriteLine("  ╚═══════════════════════════════════════╝\n");
        Console.ResetColor();
    }
}
