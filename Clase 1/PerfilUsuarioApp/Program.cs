Console.Write("Nombre: ");
string nombre = Console.ReadLine() ?? "";
Console.Write("Edad: ");
string edadInput = Console.ReadLine() ?? "";
Console.Write("Ciudad: ");
string ciudad = Console.ReadLine() ?? "";
Console.WriteLine();
// Presentacion completa usando interpolacion de cadenas
Console.WriteLine($"Hola, {nombre}! Tienes {edadInput} años y vives en {ciudad}.");