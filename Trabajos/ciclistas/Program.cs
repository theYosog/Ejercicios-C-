using System;

class Programa3
{
    static void Main()
    {
        Console.Write("Ingrese la velocidad promedio (km/h): ");
        double velocidad = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el tiempo recorrido (horas): ");
        double tiempo = double.Parse(Console.ReadLine());

        double distancia = velocidad * tiempo;
        Console.WriteLine("La distancia recorrida es: {0:F2} km", distancia);
    }
}
