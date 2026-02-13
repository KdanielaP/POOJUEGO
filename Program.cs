using System;

Guerrero guerrero = new Guerrero("Arthas", "Aliado");
Mago mago = new Mago("Merlín", "Villano");

Console.WriteLine("=== SISTEMA DE PERSONAJES ===\n");

guerrero.Atacar();
mago.RecibirDanio(guerrero.Ataque);

Console.WriteLine();

mago.Atacar();
guerrero.RecibirDanio(mago.Ataque);

Console.WriteLine("\nCombate finalizado.");
