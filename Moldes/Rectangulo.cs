namespace SistemaFigurasGeometricas.Moldes;

 class Rectangulo : Figura
{
    private double Ancho { get; set; }
    private double Alto { get; set; }

    public Rectangulo(string nombre, double ancho, double alto)
    {
        Nombre = nombre;
        Ancho = ancho;
        Alto = alto;
    }


    public override double CalcularArea()
    {
        return Ancho * Alto;
    }

    public override double CalcularPerimetro()
    {
        return 2 * Ancho * Alto;
    }
}