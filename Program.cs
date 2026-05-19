using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Sistema de Cafeteria");

        Console.WriteLine("\nIngresa los datos de la primera bebida");
        Console.Write("Nombre: ");
        string nombre1 = Console.ReadLine();

        Console.Write("Tamano: ");
        string tamano1 = Console.ReadLine();

        Console.Write("Precio: ");
        double precio1 = Convert.ToDouble(Console.ReadLine());

        Bebida bebida1 = new Bebida(nombre1, tamano1, precio1);

        Console.WriteLine("\nIngresa los datos de la segunda bebida");
        Console.Write("Nombre: ");
        string nombre2 = Console.ReadLine();

        Console.Write("Tamano: ");
        string tamano2 = Console.ReadLine();

        Console.Write("Precio: ");
        double precio2 = Convert.ToDouble(Console.ReadLine());

        Bebida bebida2 = new Bebida(nombre2, tamano2, precio2);

        Console.WriteLine("\nIngresa los datos de la tercera bebida");
        Console.Write("Nombre: ");
        string nombre3 = Console.ReadLine();

        Console.Write("Tamano: ");
        string tamano3 = Console.ReadLine();

        Console.Write("Precio: ");
        double precio3 = Convert.ToDouble(Console.ReadLine());

        Bebida bebida3 = new Bebida(nombre3, tamano3, precio3);

        Console.WriteLine(bebida2.aplicarDescuento(15));

        Console.WriteLine(bebida1.preparar());
        Console.WriteLine(bebida2.preparar());
        Console.WriteLine(bebida3.preparar());

        Console.WriteLine();

        Console.WriteLine(bebida1.mostrarDescripcion());
        Console.WriteLine(bebida2.mostrarDescripcion());
        Console.WriteLine(bebida3.mostrarDescripcion());
    }
}