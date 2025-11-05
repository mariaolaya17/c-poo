using System;

public class Lapicero
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Marca { get; set; }
    public double CantidadTinta { get; set; }

    public void Escribir()
    {
        Console.WriteLine("El lapicero está escribiendo nustras desgracias");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Lapicero lapicero1 = new Lapicero();

        lapicero1.Color = "Negro";
        lapicero1.Tamaño = "Grande";
        lapicero1.Marca = "Pilot";
        lapicero1.CantidadTinta = 3.5;

        Console.WriteLine($"Color: {lapicero1.Color}");
        Console.WriteLine($"Tamaño: {lapicero1.Tamaño}");
        Console.WriteLine($"Marca: {lapicero1.Marca}");
        Console.WriteLine($"Cantidad de tinta: {lapicero1.CantidadTinta} ml");

        lapicero1.Escribir();
    }
}
