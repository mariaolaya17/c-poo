using System;

public class Tablero
{
    public string Color { get; set; }
    public string Tamaño { get; set; }
    public string Material { get; set; }
    public double Ancho { get; set; }
    public double Altura { get; set; }

    public void Escribir()
    {
        Console.WriteLine("Se está escribiendo en el tablero ");
    }

    public void Borrar()
    {
        Console.WriteLine("Se está borrando el tablero ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Tablero tablero1 = new Tablero();

        tablero1.Color = "Verde";
        tablero1.Tamaño = "Grande";
        tablero1.Material = "Acrílico";
        tablero1.Ancho = 1.5;
        tablero1.Altura = 1.0;

        Console.WriteLine($"Color: {tablero1.Color}");
        Console.WriteLine($"Tamaño: {tablero1.Tamaño}");
        Console.WriteLine($"Material: {tablero1.Material}");
        Console.WriteLine($"Ancho: {tablero1.Ancho} m");
        Console.WriteLine($"Altura: {tablero1.Altura} m");

        tablero1.Escribir();
        tablero1.Borrar();
    }
}
