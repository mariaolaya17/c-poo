using System;

public class Impresora
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Diseño { get; set; }
    public string Marca { get; set; }

    public void Imprimir()
    {
        Console.WriteLine("La impresora está imprimiendo lo que necesites");
    }

    public void Interconectarse()
    {
        Console.WriteLine("La impresora se está conectando al computador ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Impresora impresora1 = new Impresora();

        impresora1.Color = "Blanca";
        impresora1.Tamaño = "Mediana";
        impresora1.Diseño = "Compacto";
        impresora1.Marca = "HP";

        Console.WriteLine($"Color: {impresora1.Color}");
        Console.WriteLine($"Tamaño: {impresora1.Tamaño}");
        Console.WriteLine($"Diseño: {impresora1.Diseño}");
        Console.WriteLine($"Marca: {impresora1.Marca}");

        impresora1.Interconectarse();
        impresora1.Imprimir();
    }
}
