using System;

class Ventana
{
    public string Color;
    public string Material;
    public double Perimetro;
    public string Tamaño;

    public void Abrir()
    {
        Console.WriteLine("La ventana se ha abierto.");
    }

    public void Cerrar()
    {
        Console.WriteLine("La ventana se ha cerrado.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Ventana ventana1 = new Ventana();

        ventana1.Color = "Blanca";
        ventana1.Material = "Aluminio";
        ventana1.Perimetro = 4.5;
        ventana1.Tamaño = "Mediana";

        Console.WriteLine("Información de la Ventana:");
        Console.WriteLine($"Color: {ventana1.Color}");
        Console.WriteLine($"Material: {ventana1.Material}");
        Console.WriteLine($"Perímetro: {ventana1.Perimetro} m");
        Console.WriteLine($"Tamaño: {ventana1.Tamaño}\n");

        ventana1.Abrir();
        ventana1.Cerrar();
    }
}
