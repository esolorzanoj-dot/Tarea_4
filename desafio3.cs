using System;

class Program
{
    static void Main()
    {
        
        CalcularPromedioMaestro();
    }

    static void CalcularPromedioMaestro()
    {
        double sumaDeNotas = 0;
        int cantidadDeNotas = 0;
        string entrada = "";

        Console.WriteLine("--- Bienvenido, Profesor ---");
        Console.WriteLine("Ingrese las notas (1-10) o escriba 'fin' para terminar:");

      
        do
        {
            Console.Write("Ingrese nota: ");
            entrada = Console.ReadLine().ToLower().Trim();

            if (entrada != "fin")
            {
                
                if (double.TryParse(entrada, out double nota))
                {
                    
                    if (nota >= 1 && nota <= 10)
                    {
                        sumaDeNotas += nota; 
                        cantidadDeNotas++;    
                    }
                    else
                    {
                        Console.WriteLine("Alerta: La nota debe estar entre 1 y 10.");
                    }
                }
                else
                {
                    Console.WriteLine("Error: Entrada no válida. Solo números o 'fin'.");
                }
            }

        } while (entrada != "fin"); 
        
        if (cantidadDeNotas > 0)
        {
            double promedio = sumaDeNotas / cantidadDeNotas;
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Promedio final del alumno: " + promedio);
        }
        else
        {
            Console.WriteLine("No se ingresaron notas válidas.");
        }
    }
}