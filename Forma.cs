namespace ProyectoFormas
{
    public class Forma
    {
        public string Nombre { get; set; } = "Forma";
        public virtual double CalcularArea() => 0.0;
    }
}