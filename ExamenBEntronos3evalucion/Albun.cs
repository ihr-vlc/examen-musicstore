using System;
using System.Collections.Generic;
using System.Text;

namespace ExamenBEntronos3evalucion
{
    public class Albun
    {
        private string titulo;
        private string artista;
        private int anyo;
        private bool disponible;



        public Albun(string titulo, string artista, int anyo, bool disponible)
        {
            this.titulo = titulo;
            this.artista = artista;
            this.anyo = anyo;
            this.disponible = disponible;
        }

        public Albun()
        {
            
        }



        public string Titulo { get; set; }
        public string Artista { get; set; }
        public int Anyo { get; set; }
        public bool Disponible { get; set; }


        public override string ToString()
        {
            return $"{this.titulo};{this.artista};{this.anyo}";
        }
    }
}
