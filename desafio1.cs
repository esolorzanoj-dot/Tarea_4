using System;

class Program
{
    static void Main()
    {
        Console.Write("Por favor, ingresa un número entero positivo: ");
        
        if (int.TryParse(Console.ReadLine(), out int numeroLimite) && numeroLimite > 0)
        {
            Console.WriteLine($"Números pares desde 1 hasta {numeroLimite}:");
            
            for (int i = 1; i <= numeroLimite; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
        else
        {
            Console.WriteLine("Error: Debes ingresar un número entero positivo válido.");
        }
    }
}