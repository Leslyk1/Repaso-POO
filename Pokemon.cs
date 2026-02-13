using System;

class Pokemon
{
    public string Nombre { get; set; }
    public int Vida { get; set; }
    public int Ataque { get; set; }
    public TipoPokemon Tipo { get; set; }

    public Pokemon(string nombre, int vida, int ataque, TipoPokemon tipo)
    {
        Nombre = nombre;
        Vida = vida;
        Ataque = ataque;
        Tipo = tipo;
    }

    public virtual void Atacar(Pokemon enemigo)
    {
        Console.WriteLine($"{Nombre} ataca a {enemigo.Nombre}");

        enemigo.Vida -= Ataque;
    }

    public void MostrarInfo()
    {
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Vida: {Vida}");
        Console.WriteLine($"Ataque: {Ataque}");
        Console.WriteLine($"Tipo: {Tipo}");
    }
}
