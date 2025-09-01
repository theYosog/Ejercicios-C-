using System;

class Programa9
{
    static void Main()
    {
        Console.Write("Ingrese la calificación del estudiante: ");
        int nota = int.Parse(Console.ReadLine());

        switch (nota / 10)
        {
            case 10:
            case 9:
            case 8:
            case 7:
                Console.WriteLine("Aprobado");
                break;
            case 6:
            case 5:
                Console.WriteLine("Recuperación");
                break;
            default:
                Console.WriteLine("Reprobado");
                break;
        }
    }
}
