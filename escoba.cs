using System;

public class Escoba
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Material { get; set; }

    public void Barrer()
    {
        Console.WriteLine("La escoba está barriendo todo lo sucio como tuu");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Escoba escoba1 = new Escoba();

        escoba1.Color = "Roja";
        escoba1.Tamaño = "Mediana";
        escoba1.Material = "Plástico y cerdas sintéticas";

        Console.WriteLine($"Color: {escoba1.Color}");
        Console.WriteLine($"Tamaño: {escoba1.Tamaño}");
        Console.WriteLine($"Material: {escoba1.Material}");

        escoba1.Barrer();
    }
}
