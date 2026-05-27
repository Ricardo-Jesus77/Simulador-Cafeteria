using System;

class BebidaCaliente : Bebida
{
    // atributo
    private float temperatura;

    // propiedad
    public float Temperatura
    {
        get { return temperatura; }
        set { temperatura = value; }
    }

    // constructor
    public BebidaCaliente(string nombre, string tamano, float temperatura, double precio)
        : base(nombre, tamano, precio)
    {
        this.temperatura = temperatura;
    }

    // metodo override
    public override string preparar()
    {
        return "Estamos preparando un : " + nombre +
               " caliente a " + temperatura +
               " grados tamano : " + tamano;
    }
}