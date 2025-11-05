using System;

class Televisor
{
    public string Modelo;
    public string Color;
    public string Material;
    public string Marca;
    public double Tamaño;

    public void DarImagen()
    {
        Console.WriteLine("El televisor está mostrando imagen");
    }

    public void DarSonido()
    {
        Console.WriteLine("El televisor está emitiendo sonido");
    }

    public void Prender()
    {
        Console.WriteLine("El televisor se ha encendido");
    }

    public void Apagar()
    {
        Console.WriteLine("El televisor se ha apagado");
    }

    public void Manipular()
    {
        Console.WriteLine("Se está cambiando el canal o el volumen del televisor");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Televisor miTelevisor = new Televisor();

        miTelevisor.Modelo = "SmartTV X5000";
        miTelevisor.Color = "Negro";
        miTelevisor.Material = "Plástico y metal";
        miTelevisor.Marca = "Samsung";
        miTelevisor.Tamaño = 55.0;

        Console.WriteLine("Información del Televisor:");
        Console.WriteLine($"Modelo: {miTelevisor.Modelo}");
        Console.WriteLine($"Color: {miTelevisor.Color}");
        Console.WriteLine($"Material: {miTelevisor.Material}");
        Console.WriteLine($"Marca: {miTelevisor.Marca}");
        Console.WriteLine($"Tamaño: {miTelevisor.Tamaño} pulgadas\n");

        miTelevisor.Prender();
        miTelevisor.DarImagen();
        miTelevisor.DarSonido();
        miTelevisor.Manipular();
        miTelevisor.Apagar();
    }
}
