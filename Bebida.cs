using System;

class Bebida
{
    // atributos
    protected string nombre;
    protected string tamano;
    protected double precio;

    // propiedades
    public double Precio
    {
        get { return precio; }
    }

    // constructor
    public Bebida(string nombre, string tamano, double precio)
    {
        this.nombre = nombre;
        this.tamano = tamano;
        this.precio = precio;
    }

    // metodo virtual
    public virtual string preparar()
    {
        return "\nPreparando un " + nombre + " tamano " + tamano + "...";
    }

    // metodo aplicar descuento
    public string aplicarDescuento(double porcentaje)
    {
        precio = precio - (precio * porcentaje / 100);

        return "\nSe aplico un descuento del " + porcentaje + "% a " + nombre;
    }

    // metodo mostrar descripcion
    public string mostrarDescripcion()
    {
        return "Esto es un " + nombre + " de tamano " + tamano + " con un costo de $" + precio;
    }
}