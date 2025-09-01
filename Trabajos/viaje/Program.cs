using System;

class Programa2
{
    static void Main()
    {
        const double DISTANCIA = 40;
        Console.Write("Ingrese la velocidad promedio (km/h): ");
        double velocidad = double.Parse(Console.ReadLine());

        double tiempo = DISTANCIA / velocidad;
        Console.WriteLine("El tiempo estimado de viaje es: {0:F2} horas", tiempo);
    }
}
