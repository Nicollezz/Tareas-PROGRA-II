using System;

namespace dispositivoElectronicoInterfaz
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Telefono miTelefono = new Telefono("Apple", "iPhone 15 Pro");
            Laptop miLaptop = new Laptop("Lenovo", "ThinkPad X1 Carbon", 92);

           
            Console.WriteLine("1. ESTADO INICIAL");
            miTelefono.MostrarEstado();
            Console.WriteLine($"");
            miLaptop.MostrarEstado();
            Console.WriteLine();
            Console.WriteLine($"");

            
            Console.WriteLine("2. ACCIÓN: ENCENDER DISPOSITIVOS");
            Console.WriteLine($"");
            miTelefono.Encender();
            Console.WriteLine($"");
            miLaptop.Encender();
            Console.WriteLine();
            Console.WriteLine($"");

            
            Console.WriteLine("3. NUEVO ESTADO");
            miTelefono.MostrarEstado();
            miLaptop.MostrarEstado();
            Console.WriteLine();
            Console.WriteLine($"");

            
            Console.WriteLine(" 4. ACCIÓN: APAGAR DISPOSITIVOS");
            Console.WriteLine($"");
            miTelefono.Apagar();
            Console.WriteLine($"");
            miLaptop.Apagar();
            Console.WriteLine();
            Console.WriteLine($"");

            
            Console.WriteLine("5. ESTADO FINAL");
            miTelefono.MostrarEstado();
            Console.WriteLine($"");
            miLaptop.MostrarEstado();

            
            Console.ReadLine();
        }
    }
}