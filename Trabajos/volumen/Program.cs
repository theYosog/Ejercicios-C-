using System;

class Programa4
{
    static void Main()
    {
        Console.Write("Ingrese la longitud del tanque (m): ");
        double longitud = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el ancho del tanque (m): ");
        double ancho = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la altura del tanque (m): ");
        double altura = double.Parse(Console.ReadLine());

        double volumen = longitud * ancho * altura;
        Console.WriteLine("El volumen del tanque es: {0:F2} m³", volumen);
    }
}
