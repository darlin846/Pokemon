using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon
{
    class Program
    {
        static void Main(string[] args)
        {
             MaestroPokemon ash = new MaestroPokemon("Ash", 15, "Kanto", 10);

        Console.WriteLine("---- MAESTRO POKÉMON ----");
            Console.WriteLine("  (\\__/)");
            Console.WriteLine("  (o^.^)");
            Console.WriteLine("  z(\")_(\")");
            Console.WriteLine($"Nombre: {ash.Nombre}");
        Console.WriteLine($"Edad: {ash.Edad}");
        Console.WriteLine($"Región: {ash.Region}");
        Console.WriteLine($"Medallas: {ash.Medallas}");
        Console.WriteLine($"Experiencia: {ash.Experiencia}");
        Console.WriteLine($"¿Es Campeón?: {ash.EsCampeon}");
        Console.WriteLine($"ID: {ash.Id}");

        
        Console.ReadLine();


        }
    }
}
