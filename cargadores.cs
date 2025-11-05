using System;

public class Cargador
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Voltaje { get; set; }
    public string Largor { get; set; }

    public void Cargar()
    {
        Console.WriteLine("El cargador está cargando el dispositivo ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        
        Cargador cargador1 = new Cargador();

        cargador1.Color = "Negro";
        cargador1.Tamaño = "Mediano";
        cargador1.Voltaje = "5V";
        cargador1.Largor = "1.5 metros";

        Console.WriteLine($"Color: {cargador1.Color}");
        Console.WriteLine($"Tamaño: {cargador1.Tamaño}");
        Console.WriteLine($"Voltaje: {cargador1.Voltaje}");
        Console.WriteLine($"Largor: {cargador1.Largor}");

        cargador1.Cargar();
    }
}
