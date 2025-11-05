using System;

public class Silla
{
   
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Material { get; set; }
    public string Modelo { get; set; }

    public void Desplazamiento()
    {
        Console.WriteLine($"La silla modelo {Modelo} se está desplazando suavemente ");
    }
}

class Program
{
    static void Main(string[] args)
    {
   
        Silla silla1 = new Silla();

        silla1.Color = "Negro";
        silla1.Tamaño = "Grande";
        silla1.Material = "Metal";
        silla1.Modelo = "ErgoX";

        Console.WriteLine($"Color: {silla1.Color}");
        Console.WriteLine($"Tamaño: {silla1.Tamaño}");
        Console.WriteLine($"Material: {silla1.Material}");
        Console.WriteLine($"Modelo: {silla1.Modelo}");

        silla1.Desplazamiento();
    }
}
