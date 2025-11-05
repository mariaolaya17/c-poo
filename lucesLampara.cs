using System;

public class LucesLampara
{
    public string Voltaje { get; set; }
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Forma { get; set; }

    public void Iluminar()
    {
        Console.WriteLine("La lámpara está iluminandonos");
    }
}

class Program
{
    static void Main(string[] args)
    {
        LucesLampara lampara1 = new LucesLampara();

        lampara1.Voltaje = "110 voltios";
        lampara1.Color = "Blanca";
        lampara1.Tamaño = "Mediana";
        lampara1.Forma = "Redonda";

        Console.WriteLine($"Voltaje: {lampara1.Voltaje}");
        Console.WriteLine($"Color: {lampara1.Color}");
        Console.WriteLine($"Tamaño: {lampara1.Tamaño}");
        Console.WriteLine($"Forma: {lampara1.Forma}");

        lampara1.Iluminar();
    }
}
