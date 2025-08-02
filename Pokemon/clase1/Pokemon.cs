using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace Pokemon.clase1
{
    public class Pokemon
    {
        private string especie;
        private string tipo;
        private int nivel;
        private int salud;
        private bool evolucionado;
        private string sonido;
        private string codigo;


        public Pokemon(string especie, string tipo, int nivel, string sonido)
        {
            this.especie = especie;
            this.tipo = tipo;
            this.nivel = nivel;
            this.sonido = sonido;

            this.salud = nivel * 10;
            this.evolucionado = nivel >= 16;
            this.codigo = $"PK-{especie.Substring(0, 2).ToUpper()}{nivel}";
        }
    }

    public class MaestroPokemon
    {
        private string nombre;
        private int edad;
        private string region;
        private int medallas;
        private int experiencia;
        private bool esCampeon;
        private string id;

        private List<Pokemon> pokemones;


        public MaestroPokemon(string nombre, int edad, string region, int medallas)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.region = region;
            this.medallas = medallas;
            this.pokemones = new List<Pokemon>();

            this.experiencia = medallas * 100;
            this.esCampeon = medallas >= 8;
            this.id = $"MP-{region.Substring(0, 2).ToUpper()}-{nombre.Substring(0, 2).ToUpper()}";
        }

        public void AgregarPokemon(Pokemon p)
        {
            pokemones.Add(p);
        }
    }
}





