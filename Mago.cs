public class Mago : Personaje
{
    public Mago(string nombre, string bando)
        : base(nombre, bando, 80, 35)
    {
    }

    public override void Atacar()
    {
        Console.WriteLine($"{Nombre} (Mago) lanza un hechizo");
    }
}
