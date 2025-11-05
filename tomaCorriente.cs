using System;

class Tomacorriente
{
    public string Color;
    public string Forma;
    public int Voltaje;
    public int Puertos;
    public int Cantidad;

    public void PasarCorriente()
    {
        Console.WriteLine("El tomacorriente está pasando corriente eléctrica.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Tomacorriente toma1 = new Tomacorriente();

        toma1.Color = "Blanco";
        toma1.Forma = "Rectangular";
        toma1.Voltaje = 110;
        toma1.Puertos = 2;
        toma1.Cantidad = 4;

        Console.WriteLine("Información del Tomacorriente:");
        Console.WriteLine($"Color: {toma1.Color}");
        Console.WriteLine($"Forma: {toma1.Forma}");
        Console.WriteLine($"Voltaje: {toma1.Voltaje}V");
        Console.WriteLine($"Puertos: {toma1.Puertos}");
        Console.WriteLine($"Cantidad: {toma1.Cantidad}\n");

        toma1.PasarCorriente();
    }
}
