using System;

public class Marcador
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Marca { get; set; }
    public double CantidadTinta { get; set; }

    public void Escribir()
    {
        Console.WriteLine("El marcador está escribiendo ");
    }

    public void Resaltar()
    {
        Console.WriteLine("El marcador está resaltando ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Marcador marcador1 = new Marcador();

        marcador1.Color = "Amarillo";
        marcador1.Tamaño = "Mediano";
        marcador1.Marca = "Sharpie";
        marcador1.CantidadTinta = 2.5;

        Console.WriteLine($"Color: {marcador1.Color}");
        Console.WriteLine($"Tamaño: {marcador1.Tamaño}");
        Console.WriteLine($"Marca: {marcador1.Marca}");
        Console.WriteLine($"Cantidad de tinta: {marcador1.CantidadTinta} ml");

        marcador1.Escribir();
        marcador1.Resaltar();
    }
}
