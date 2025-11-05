using System;

public class Casillero
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public double Perimetro { get; set; }
    public int Compartimientos { get; set; }

    public void GuardarCosas()
    {
        Console.WriteLine("Has guardado tus cosas en el casillero ");
    }

    public void Abrir()
    {
        Console.WriteLine("El casillero se ha abierto ");
    }

    public void Cerrar()
    {
        Console.WriteLine("El casillero se ha cerrado ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Casillero casillero1 = new Casillero();

        casillero1.Color = "Rojo";
        casillero1.Tamaño = "Mediano";
        casillero1.Perimetro = 3.5;
        casillero1.Compartimientos = 4;

        Console.WriteLine($"Color: {casillero1.Color}");
        Console.WriteLine($"Tamaño: {casillero1.Tamaño}");
        Console.WriteLine($"Perímetro: {casillero1.Perimetro} metros");
        Console.WriteLine($"Compartimientos: {casillero1.Compartimientos}");

        casillero1.Abrir();
        casillero1.GuardarCosas();
        casillero1.Cerrar();
    }
}
