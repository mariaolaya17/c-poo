using System;

public class Interruptor
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Material { get; set; }
    public string Diseño { get; set; }

    public void Encender()
    {
        Console.WriteLine("El interruptor se ha encendido ");
    }

    public void Apagar()
    {
        Console.WriteLine("El interruptor se ha apagado ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Interruptor interruptor1 = new Interruptor();

        interruptor1.Color = "Blanco";
        interruptor1.Tamaño = "Pequeño";
        interruptor1.Material = "Plástico";
        interruptor1.Diseño = "Moderno";

        Console.WriteLine($"Color: {interruptor1.Color}");
        Console.WriteLine($"Tamaño: {interruptor1.Tamaño}");
        Console.WriteLine($"Material: {interruptor1.Material}");
        Console.WriteLine($"Diseño: {interruptor1.Diseño}");

        interruptor1.Encender();
        interruptor1.Apagar();
    }
}
