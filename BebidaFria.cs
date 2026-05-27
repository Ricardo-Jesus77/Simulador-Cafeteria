using System;

class BebidaFria : Bebida
{
    // atributo
    private int cantidadHielo;

    // propiedad
    public int CantidadHielo
    {
        get { return cantidadHielo; }
        set { cantidadHielo = value; }
    }

    // constructor
    public BebidaFria(string nombre, string tamano, int cantidadHielo, double precio)
        : base(nombre, tamano, precio)
    {
        this.cantidadHielo = cantidadHielo;
    }

    // metodo override
    public override string preparar()
    {
        return "Estamos preparando un : " + nombre +
               " Helado (Con " + cantidadHielo +
               " cubos de hielo) tamano : " + tamano;
    }
}