using System;

class Program
{
    static void Main()
    {
        Pokemon fuego = new PokemonFuego("Charmander", 100, 20);
        Pokemon agua = new PokemonAgua("Squirtle", 100, 18);

        Console.WriteLine("BATALLA POKEMON \n");

        fuego.MostrarInfo();
        Console.WriteLine();

        agua.MostrarInfo();
        Console.WriteLine("\n COMIENZA LA BATALLA \n");

        fuego.Atacar(agua);
        Console.WriteLine($"Vida de {agua.Nombre}: {agua.Vida}\n");

        agua.Atacar(fuego);
        Console.WriteLine($"Vida de {fuego.Nombre}: {fuego.Vida}");
    }
}
