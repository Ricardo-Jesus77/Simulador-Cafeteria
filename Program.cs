using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // lista basada en la superclase
        List<Bebida> pedido = new List<Bebida>();

        // bebidas calientes
        pedido.Add(new BebidaCaliente("Cafe Americano", "Grande", 90.5f, 45));
        pedido.Add(new BebidaCaliente("Chocolate", "Mediano", 95f, 50));

        // bebidas frias
        pedido.Add(new BebidaFria("Frappe", "Grande", 6, 70));
        pedido.Add(new BebidaFria("Cafe Helado", "Mediano", 4, 55));
        pedido.Add(new BebidaFria("Te Helado", "Chico", 3, 40));

        double total = 0;

        // polimorfismo
        foreach (Bebida bebida in pedido)
        {
            Console.WriteLine(bebida.preparar());

            // pattern matching
            if (bebida is BebidaCaliente caliente)
            {
                if (caliente.Temperatura > 88)
                {
                    Console.WriteLine("[!] ADVERTENCIA: ¡Cuidado, bebida muy caliente!");
                }
            }

            total += bebida.Precio;

            Console.WriteLine();
        }

        Console.WriteLine("Total del pedido: $" + total);
    }
}