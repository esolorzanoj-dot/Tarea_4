using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa un número entero positivo: ");
        
        if (int.TryParse(Console.ReadLine(), out int numero) && numero > 0)
        {
            
            if (numero == 1)
            {
                Console.WriteLine("El 1 no es un número primo.");
                return; 
            }

            bool esPrimo = true; 

            
            for (int i = 2; i < numero; i++)
            {
                if (numero % i == 0) 
                {
                    esPrimo = false; 
                    break;           
                }
            }

            if (esPrimo)
            {
                Console.WriteLine($"El número {numero} es primo.");
            }
            else
            {
                Console.WriteLine($"El número {numero} NO es primo.");
            }
        }
        else
        {
            Console.WriteLine("Por favor, ingresa un número válido.");
        }
    }
}