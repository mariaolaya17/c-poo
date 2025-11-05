using System;

public class Puerta
{
    public double Perimetro { get; set; }
    public string Tamaño { get; set; }
    public string Material { get; set; }

    public void Abrir()
    {
        Console.WriteLine("La puerta se está abriendo ");
    }

    public void Cerrar()
    {
        Console.WriteLine("La puerta se está cerrando ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Puerta puerta1 = new Puerta();

        puerta1.Perimetro = 6.5;
        puerta1.Tamaño = "Grande";
        puerta1.Material = "Madera";

        Console.WriteLine($"Perímetro: {puerta1.Perimetro} m");
        Console.WriteLine($"Tamaño: {puerta1.Tamaño}");
        Console.WriteLine($"Material: {puerta1.Material}");

        puerta1.Abrir();
        puerta1.Cerrar();
    }
}
