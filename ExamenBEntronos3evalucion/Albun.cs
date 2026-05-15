using System;
using System.Collections.Generic;
using System.Text;

namespace ExamenBEntronos3evalucion
{
    internal class Albun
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


        public string getTitulo() => titulo;
        public string getArtista() => artista;
        public int getAnyo() => anyo;
        public bool isDisponible() => disponible;


        public override string ToString()
        {
            return $"{this.titulo};{this.artista};{this.anyo}";
        }
    }
}
