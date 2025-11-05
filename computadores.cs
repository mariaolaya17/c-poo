using System;

public class Computador
{
    public string Color { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public string Tamaño { get; set; }

    public void Prender()
    {
        Console.WriteLine("El computador se está encendiendo ");
    }

    public void Apagar()
    {
        Console.WriteLine("El computador se está apagando ");
    }

    public void ManipularImagen()
    {
        Console.WriteLine("El computador está procesando una imagen ");
    }

    public void ManipularSonido()
    {
        Console.WriteLine("El computador está reproduciendo sonido ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Computador pc1 = new Computador();

        pc1.Color = "Negro";
        pc1.Marca = "Dell";
        pc1.Modelo = "Inspiron 15";
        pc1.Tamaño = "15.6 pulgadas";

        Console.WriteLine($"Color: {pc1.Color}");
        Console.WriteLine($"Marca: {pc1.Marca}");
        Console.WriteLine($"Modelo: {pc1.Modelo}");
        Console.WriteLine($"Tamaño: {pc1.Tamaño}");

        pc1.Prender();
        pc1.ManipularImagen();
        pc1.ManipularSonido();
        pc1.Apagar();
    }
}
