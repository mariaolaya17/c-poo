using System;

public class AireAcondicionado
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Marca { get; set; }
    public string Voltaje { get; set; }

    public void ProduceAire()
    {
        Console.WriteLine("El aire acondicionado está produciendo aire tontis");
    }
}

class Program
{
    static void Main(string[] args)
    {
        AireAcondicionado aireAcondicionado1 = new AireAcondicionado();

        aireAcondicionado1.Color = "Blanco";
        aireAcondicionado1.Tamaño = "Grande";
        aireAcondicionado1.Voltaje = "240 voltios";
        aireAcondicionado1.Marca = "Oster";

        Console.WriteLine($"Color: {aireAcondicionado1.Color}");
        Console.WriteLine($"Tamaño: {aireAcondicionado1.Tamaño}");
        Console.WriteLine($"Voltaje: {aireAcondicionado1.Voltaje}");
        Console.WriteLine($"Marca: {aireAcondicionado1.Marca}");

        aireAcondicionado1.ProduceAire();
    }
}

