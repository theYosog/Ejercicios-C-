using System;

class Programa5
{
    static void Main()
    {
        const double BALDE = 20;

        Console.Write("Ingrese el volumen promedio por vaca (litros): ");
        double litrosPorVaca = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el número de vacas ordeñadas: ");
        int vacas = int.Parse(Console.ReadLine());

        double totalLitros = litrosPorVaca * vacas;
        double totalBaldes = totalLitros / BALDE;

        Console.WriteLine("La producción total es: {0:F2} baldes", totalBaldes);
    }
}
