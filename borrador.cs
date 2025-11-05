using System;

public class Borrador
{
    public string Color { get; set; }
    public string Material { get; set; }
    public string Tamaño { get; set; }

    public void Borrar()
    {
        Console.WriteLine("El borrador está borrando el tablero ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Borrador borrador1 = new Borrador();

        borrador1.Color = "Gris";
        borrador1.Tamaño = "Mediano";
        borrador1.Material = "Yeso";

        Console.WriteLine($"Color: {borrador1.Color}");
        Console.WriteLine($"Material: {borrador1.Material}");
        Console.WriteLine($"Tamaño: {borrador1.Tamaño}");

        borrador1.Borrar();
    }
}
