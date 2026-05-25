using System;

namespace dispositivoElectronicoInterfaz
{
    public interface IDispositivoElectronico
    {
        void Encender();
        void Apagar();
        void MostrarEstado();
    }
}