public class Guerrero : Personaje
{
    public Guerrero(string nombre, string bando)
        : base(nombre, bando, 120, 25)
    {
    }

    public override void Atacar()
    {
        Console.WriteLine($"{Nombre} (Guerrero) ataca con espada");
    }
}
