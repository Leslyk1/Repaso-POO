using System;

class PokemonAgua : Pokemon
{
    public PokemonAgua(string nombre, int vida, int ataque)
        : base(nombre, vida, ataque, TipoPokemon.Agua)
    {
    }

    public override void Atacar(Pokemon enemigo)
    {
        int daño = Ataque;

       
        if (enemigo.Tipo == TipoPokemon.Fuego)
        {
            daño += 10;
            Console.WriteLine("¡Ataque súper efectivo!");
        }

        enemigo.Vida -= daño;

        Console.WriteLine($"{Nombre} lanza chorro de agua causando {daño} de daño");
    }
}
