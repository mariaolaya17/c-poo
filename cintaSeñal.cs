using System;

public class CintaSeñal
{
    public string Color { get; set; }
    public string Diseño { get; set; }
    public string Tamaño { get; set; }
    public int Cantidad { get; set; }
    public string Material { get; set; }

    public void Señalar()
    {
        Console.WriteLine("La cinta de señal está señalando una zona de precaución ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        CintaSeñal cinta1 = new CintaSeñal();

        cinta1.Color = "Amarillo con negro";
        cinta1.Diseño = "Rayado";
        cinta1.Tamaño = "30 metros";
        cinta1.Cantidad = 5;
        cinta1.Material = "Plástico";

        Console.WriteLine($"Color: {cinta1.Color}");
        Console.WriteLine($"Diseño: {cinta1.Diseño}");
        Console.WriteLine($"Tamaño: {cinta1.Tamaño}");
        Console.WriteLine($"Cantidad: {cinta1.Cantidad}");
        Console.WriteLine($"Material: {cinta1.Material}");

        cinta1.Señalar();
    }
}
