using System;
Console.Write("Ingresa tu peso (kg): ");
string InputPeso = Console.ReadLine() ?? "";
double Peso = double.Parse(InputPeso);
Console.Write("Ingresa tu altura (m): ");
string InputAltura = Console.ReadLine() ?? "";
double Altura = double.Parse(InputAltura);
double Imc = Peso / (Altura * Altura);
// Determinar la categoria usando condicionales
string Categoria = "";
if (Imc < 18.5)
{
    Categoria = "Bajo peso";
}
else if (Imc >= 18.5 && Imc <= 24.9)
{
    Categoria = "Peso normal";
}
else if (Imc >= 25.0 && Imc <= 29.9)
{
    Categoria = "Sobrepeso";
}
else
{
    Categoria = "Obesidad";
}
Console.WriteLine();
// Mostrar los resultados IMC formateado a 1 decimal usando :F1
Console.WriteLine($"Tu IMC es: {Imc:F1}");
Console.WriteLine($"Categoria: {Categoria}");