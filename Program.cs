using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        // Configuración crítica para que ¿ ¡ á é í ó ú ñ se vean correctamente en Windows
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Diccionario (inglés → español) - case-insensitive
        var diccionario = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "hello", "hola" },
            { "world", "mundo" },
            { "good", "bueno" },
            { "morning", "mañana" },
            { "thanks", "gracias" },
            { "thank", "gracias" },
            { "you", "tú" },
            { "yes", "sí" },
            { "no", "no" },
            { "house", "casa" },
            { "car", "auto" },
            { "i", "yo" },
            { "am", "soy" },
            { "love", "amor" },
            { "food", "comida" },
            { "water", "agua" }
        };

        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("     Traductor Básico Inglés → Español v2.0     ");
        Console.WriteLine("═══════════════════════════════════════════════\n");

        bool salir = false;

        while (!salir)
        {
            MostrarMenu();
            string? opcion = Console.ReadLine()?.Trim();

            switch (opcion)
            {
                case "1":
                    TraducirFrase(diccionario);
                    break;

                case "2":
                    AgregarPalabra(diccionario);
                    break;

                case "3":
                    MostrarDiccionario(diccionario);
                    break;

                case "0":
                    salir = true;
                    Console.WriteLine("\n¡Gracias por usar el traductor! 👋\n");
                    break;

                default:
                    Console.WriteLine("\nOpción no válida. Por favor elija 0–3.\n");
                    break;
            }

            if (!salir)
            {
                Console.WriteLine("Presione ENTER para continuar...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine("════════════════════ MENÚ ════════════════════");
        Console.WriteLine("1. Traducir una frase");
        Console.WriteLine("2. Agregar o modificar palabra");
        Console.WriteLine("3. Ver diccionario actual");
        Console.WriteLine("0. Salir");
        Console.Write("\n→ Seleccione una opción: ");
    }

    static void TraducirFrase(Dictionary<string, string> diccionario)
    {
        Console.Write("\nEscribe la frase en inglés: ");
        string? texto = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(texto))
        {
            Console.WriteLine("\nNo ingresaste ninguna frase.\n");
            return;
        }

        // Expresión regular: palabras (incluye contracciones como I'm) y puntuación por separado
        string patron = @"(\w+(?:'\w+)?)|([^\w\s']+)";
        var matches = Regex.Matches(texto, patron);

        var resultado = new List<string>();

        foreach (Match match in matches)
        {
            string token = match.Value;

            if (Regex.IsMatch(token, @"^\w"))  // es palabra o contracción
            {
                string palabraLimpia = token.ToLower();

                if (diccionario.TryGetValue(palabraLimpia, out string? traduccion))
                {
                    // Preservar mayúscula inicial si la tenía
                    if (char.IsUpper(token[0]))
                    {
                        traduccion = char.ToUpper(traduccion[0]) + traduccion.Substring(1);
                    }
                    resultado.Add(traduccion);
                }
                else
                {
                    resultado.Add(token); // palabra desconocida → se queda igual
                }
            }
            else
            {
                resultado.Add(token); // puntuación, espacios, etc.
            }
        }

        string traduccionFinal = string.Join("", resultado);
        Console.WriteLine("\nTraducción → " + traduccionFinal);
        Console.WriteLine();
    }

    static void AgregarPalabra(Dictionary<string, string> diccionario)
    {
        Console.Write("\nPalabra en inglés     : ");
        string? ingles = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(ingles))
        {
            Console.WriteLine("\nPalabra inválida.\n");
            return;
        }

        Console.Write("Traducción en español : ");
        string? espanol = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(espanol))
        {
            Console.WriteLine("\nTraducción inválida.\n");
            return;
        }

        if (diccionario.ContainsKey(ingles))
        {
            Console.WriteLine($"\nLa palabra '{ingles}' ya existía → traducción actualizada.");
        }
        else
        {
            Console.WriteLine($"\nPalabra '{ingles}' agregada correctamente.");
        }

        diccionario[ingles] = espanol;
        Console.WriteLine();
    }

    static void MostrarDiccionario(Dictionary<string, string> diccionario)
    {
        if (diccionario.Count == 0)
        {
            Console.WriteLine("\nEl diccionario está vacío.\n");
            return;
        }

        Console.WriteLine("\nDiccionario actual (Inglés → Español):");
        Console.WriteLine("───────────────────────────────────────");

        foreach (var par in diccionario)
        {
            Console.WriteLine($"{par.Key,-18} → {par.Value}");
        }

        Console.WriteLine($"\nTotal de palabras: {diccionario.Count}\n");
    }
}
