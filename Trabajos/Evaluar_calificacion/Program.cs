using System;

class Programa8
{
    static void Main()
    {
        Console.Write("Ingrese la calificación del estudiante: ");
        int nota = int.Parse(Console.ReadLine());

        if (nota >= 70)
            Console.WriteLine("Aprobado");
        else if (nota >= 50)
            Console.WriteLine("Recuperación");
        else
            Console.WriteLine("Reprobado");
    }
}
