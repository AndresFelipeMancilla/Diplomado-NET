using System;
Console.Write("Ingresa la base: ");
string InputBase = Console.ReadLine() ?? "";
double Base = double.Parse(InputBase);
Console.Write("Ingresa la altura: ");
string InputAltura = Console.ReadLine() ?? "";
double Altura = double.Parse(InputAltura);
double Area = Base * Altura;
double Perimetro = 2 * (Base + Altura);
Console.WriteLine();
// Mostrar los resultados formateados a 2 decimales usando :F2
Console.WriteLine($"Area: {Area:F2}");
Console.WriteLine($"Perimetro: {Perimetro:F2}");