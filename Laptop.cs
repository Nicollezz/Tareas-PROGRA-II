using System;

namespace dispositivoElectronicoInterfaz
{
    public class Laptop : IDispositivoElectronico
    {
        
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public bool EstaEncendido { get; set; }
        public int NivelBateria { get; set; }

        
        public Laptop(string marca, string modelo, int nivelBateria)
        {
            Marca = marca;
            Modelo = modelo;
            EstaEncendido = false; // Inicia apagada por defecto
            NivelBateria = nivelBateria;
        }

        
        public void Encender()
        {
            EstaEncendido = true;
            Console.WriteLine($"(LAPTOP)");
            Console.WriteLine($"{Marca} {Modelo} ha sido encendida.");
        }

        public void Apagar()
        {
            EstaEncendido = false;
            Console.WriteLine($"(LAPTOP)");
            Console.WriteLine($"{Marca} {Modelo} ha sido apagada.");
        }

        public void MostrarEstado()
        {
            string estado = EstaEncendido ? "Encendida" : "Apagada";
            Console.WriteLine($"");
            Console.WriteLine($"DISPOSITIVO LAPTOP ");
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Estado: {estado}");
            Console.WriteLine($"Batería: {NivelBateria}%");
        }
    }
}