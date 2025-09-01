using System;

class Programa1
{
    static void Main()
    {
        const double MANZANA = 1428.8;
        double longitud;

        Console.Write("Ingrese la longitud del terreno en varas: ");
        longitud = double.Parse(Console.ReadLine());

        double ancho = 5; // fijo
        double areaVaras = longitud * ancho;
        double areaManzanas = areaVaras / MANZANA;

        Console.WriteLine("El área total es: {0:F4} manzanas", areaManzanas);
    }
}
