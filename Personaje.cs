using System;

public class Personaje
{
    public string Nombre { get; set; }
    public string Bando { get; set; }
    public int Vida { get; set; }
    public int Ataque { get; set; }

    public Personaje(string nombre, string bando, int vida, int ataque)
    {
        Nombre = nombre;
        Bando = bando;
        Vida = vida;
        Ataque = ataque;
    }

    public virtual void Atacar()
    {
        Console.WriteLine($"{Nombre} ataca con fuerza {Ataque}");
    }

    public void RecibirDanio(int danio)
    {
        Vida -= danio;
        Console.WriteLine($"{Nombre} recibe {danio} de daño. Vida restante: {Vida}");
    }
}
