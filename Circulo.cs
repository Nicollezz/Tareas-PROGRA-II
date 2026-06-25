using System;
namespace ProyectoFormas
{
    public class Circulo : Forma
    {
        public double Radio { get; set; }
        public override double CalcularArea() => Math.PI * Math.Pow(Radio, 2);
    }
}