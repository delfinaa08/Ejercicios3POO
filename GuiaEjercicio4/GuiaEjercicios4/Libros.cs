using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercicios4
{
    class Libro
    {
        //Atributos y propiedades
        public string titulo;
        public string autor;
        private int isbn;
        public int nropaginas;

        //Encapsulamiento
        public string Titulo
        {
            get { return titulo; }
            set { titulo = value; }
        }

        public string Autor
        {
            get { return autor; }
            set { autor = value; }
        }

        public int Isbn
        {
            get { return isbn; }
        }

        public int Nropaginas
        {
            get { return nropaginas; }
            set { nropaginas = value; }
        }


        //Constructor
        public Libro(string titulo, string autor, int isbn, int nropaginas)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.isbn = isbn;
            this.nropaginas = nropaginas;
        }

        //Metodo
        public void LibroLargo()
        {
            if(nropaginas > 300)
            {
                Console.WriteLine("El libro es largo, ya que tiene más de 300 páginas");

            }
        }
    }

}
