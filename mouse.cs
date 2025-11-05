using System;

public class Mouse
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Diseño { get; set; }

    public void DarClick()
    {
        Console.WriteLine("El mouse hizo clic ");
    }

    public void Moverlo()
    {
        Console.WriteLine("El mouse se está moviendo por la mesa");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Mouse mouse1 = new Mouse();

        mouse1.Color = "Negro";
        mouse1.Tamaño = "Mediano";
        mouse1.Diseño = "Ergonómico";

        Console.WriteLine($"Color: {mouse1.Color}");
        Console.WriteLine($"Tamaño: {mouse1.Tamaño}");
        Console.WriteLine($"Diseño: {mouse1.Diseño}");

        mouse1.Moverlo();
        mouse1.DarClick();
    }
}
