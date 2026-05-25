using System;

namespace dispositivoElectronicoInterfaz
{
    public class Telefono : IDispositivoElectronico
    {
       
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public bool EstaEncendido { get; set; }

    
        public Telefono(string marca, string modelo)
        {
            Marca = marca;
            Modelo = modelo;
            EstaEncendido = false; 
        }

        
        public void Encender()
        {
            EstaEncendido = true;
            Console.WriteLine($"(TELEFONO)");
            Console.WriteLine($"{Marca} {Modelo} ha sido encendido.");
        }

        public void Apagar()
        {
            EstaEncendido = false;
            Console.WriteLine($"(TELEFONO)");
            Console.WriteLine($"{Marca} {Modelo} ha sido apagado.");
        }

        public void MostrarEstado()
        {
            string estado = EstaEncendido ? "Encendido" : "Apagado";
            Console.WriteLine($"");
            Console.WriteLine($"DISPOSITIVO TELEFONO ");
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Estado: {estado}");
            
        }
    }
}