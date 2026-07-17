using System;
Console.WriteLine("===== MENÚ PRINCIPAL =====");
Console.WriteLine("1. Saludar");
Console.WriteLine("2. Mostrar fecha y hora");
Console.WriteLine("3. Salir");
Console.WriteLine("==========================");
Console.Write("Elige una opción: ");
// Leer la opcion elegida
string opcion = Console.ReadLine() ?? "";
Console.WriteLine();
switch (opcion)
{
    case "1":
        // Pide nombre y saluda
        Console.Write("¿Cómo te llamas? ");
        string nombre = Console.ReadLine() ?? "";
        Console.WriteLine($"¡Hola, {nombre}!");
        break;
    case "2":
        // Muestra la fecha y hora actual
        Console.WriteLine($"Fecha y hora actual: {DateTime.Now}");
        break;
    case "3":
        // Despedida y fin
        Console.WriteLine("¡Hasta luego!");
        break;
    default:
        // Manejo de cualquier otra entrada
        Console.WriteLine("Opcion no valida");
        break;
}