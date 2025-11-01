namespace SistemaFigurasGeometricas.Moldes;

class Circulo : Figura
{
    private double Radio { get; set; }

    public Circulo(string nombre, double radio)
    {
        Nombre = nombre;
        Radio = radio;
    }

    public override double CalcularArea()
    {
        return Math.PI * Math.Pow(Radio, 2);
    }

    public override double CalcularPerimetro()
    {
        return 2 * Math.PI * Radio;
    }
}