using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la cantidad de personas a encuestar: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int solteros = 0, casados = 0, viudos = 0;

        for (int i = 1; i <= n; i++)
        {
            Console.Write($"Persona {i} - Ingrese estado civil (s = soltero, c = casado, v = viudo): ");
            char estado = Convert.ToChar(Console.ReadLine().ToLower());

            if (estado == 's')
                solteros++;
            else if (estado == 'c')
                casados++;
            else if (estado == 'v')
                viudos++;
            else
                Console.WriteLine("Opción inválida, no se contabiliza.");
        }

        Console.WriteLine("\nResultados de la encuesta:");
        Console.WriteLine("Solteros: " + solteros + " (" + (solteros * 100.0 / n).ToString("F2") + "%)");
        Console.WriteLine("Casados: " + casados + " (" + (casados * 100.0 / n).ToString("F2") + "%)");
        Console.WriteLine("Viudos: " + viudos + " (" + (viudos * 100.0 / n).ToString("F2") + "%)");
    }
}
