using System;
using System.Collections.Generic;

namespace ProyectoFormas
{
    class Program
    {

        static void Main(string[] args)
        
            
        {
             Console.WriteLine("------");
            Console.WriteLine("FORMAS");
            Console.WriteLine("------");
            List<Forma> formas = new List<Forma>
            
            {
                new Circulo { Nombre = "Círculo", Radio = 5 },
                new Rectangulo { Nombre = "Rectángulo", Ancho = 4, Alto = 6 }
            };

            foreach (var f in formas)
            {
                Console.WriteLine($"{f.Nombre}: Área = {f.CalcularArea():F2}");
            }
            Console.ReadKey();
        }
    }
}