using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemon
{
    public class MaestroPokemon
    {
        private string alias;          
        private int edad;
        private string region;
        private int medallas;
        private int experiencia;
        private bool esCampeon;
        private string id;

        public MaestroPokemon(string alias, int edad, string region, int medallas)
        {
            this.alias = alias;
            this.edad = edad;
            this.region = region;
            this.medallas = medallas;

            this.experiencia = medallas * 100;
            this.esCampeon = medallas >= 8;
            this.id = $"MP-{region.Substring(0, 2).ToUpper()}-{alias.Substring(0, 2).ToUpper()}";
        }

        public object Nombre { get; internal set; }
        public object Edad { get; internal set; }
        public object Region { get; internal set; }
        public object Medallas { get; internal set; }
        public object Experiencia { get; internal set; }
        public object EsCampeon { get; internal set; }
        public object Id { get; internal set; }
    }
}
