using System;

public class Instructor
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public double Peso { get; set; }
    public double Altura { get; set; }

    public void Respirar()
    {
        Console.WriteLine($"{Nombre} está respirando profundamente cuando le entregamos burradas");
    }

    public void Hablar()
    {
        Console.WriteLine($"{Nombre} está hablando con sus estudiantes ");
    }

    public void Pensar()
    {
        Console.WriteLine($"{Nombre} está pensando en la mejor manera de enseñar o la de corcharnos");
    }

    public void Instruir()
    {
        Console.WriteLine($"{Nombre} está dando instrucciones a la clase ");
    }

    public void Enseñar()
    {
        Console.WriteLine($"{Nombre} está enseñando un nuevo tema ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Instructor instructor1 = new Instructor();

        instructor1.Nombre = "Jhon corredor";
        instructor1.Edad = 35;
        instructor1.Peso = 75.5;
        instructor1.Altura = 1.80;

        Console.WriteLine($"Nombre: {instructor1.Nombre}");
        Console.WriteLine($"Edad: {instructor1.Edad}");
        Console.WriteLine($"Peso: {instructor1.Peso} kg");
        Console.WriteLine($"Altura: {instructor1.Altura} m");

        instructor1.Respirar();
        instructor1.Pensar();
        instructor1.Hablar();
        instructor1.Instruir();
        instructor1.Enseñar();
    }
}
