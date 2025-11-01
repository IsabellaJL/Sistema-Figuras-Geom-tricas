namespace SistemaFigurasGeometricas.Moldes;

abstract class Figura
{
    public string Nombre { get; set; }
    
    public abstract double CalcularArea();
    public abstract double CalcularPerimetro();
}