using SistemaFigurasGeometricas;
using SistemaFigurasGeometricas.Moldes;

class  Program
{
    static void Main()
    {
        List<Figura> figuras = new List<Figura>();
        
        figuras.Add(new Rectangulo("Rectangulo", 7, 3));
        figuras.Add(new Circulo("Circulo", 7));

        foreach (var figura in figuras)
        {
            Console.WriteLine($"Figura: {figura.Nombre}");
            Console.WriteLine($"Área: {figura.CalcularArea():F2}");
            Console.WriteLine($"Perímetro: {figura.CalcularPerimetro():F2}");
            Console.WriteLine();
        }
    }
}