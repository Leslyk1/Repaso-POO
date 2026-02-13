using System;

class PokemonFuego : Pokemon
{
    public PokemonFuego(string nombre, int vida, int ataque)
        : base(nombre, vida, ataque, TipoPokemon.Fuego)
    {
    }

    public override void Atacar(Pokemon enemigo)
    {
        int daño = Ataque;

        
        if (enemigo.Tipo == TipoPokemon.Planta)
        {
            daño += 10;
            Console.WriteLine("¡Ataque súper efectivo!");
        }

        enemigo.Vida -= daño;

        Console.WriteLine($"{Nombre} lanza llamarada causando {daño} de daño");
    }
}
