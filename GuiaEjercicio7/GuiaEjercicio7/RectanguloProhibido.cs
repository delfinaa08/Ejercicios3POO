using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercicio7
{
    class Rectangulo
    {
        //Atributos y propiedades
        public double ancho;
        public double altura;
        double area = 0;
        double perimetro = 0;

        public double Ancho {
            get { return ancho; }
            set { ancho = value; }
        }
        public double Altura
        {
            get { return altura; }
            set { altura = value; }
        }

        //Constructor
        public Rectangulo(double ancho, double altura)
        {
            this.ancho = ancho;
            this.altura = altura;
        }

        //Metodos
        public void CalcularArea()
        {
            area = altura * ancho;
            Console.WriteLine($"El area es = {area}");
        }

        public void CalcularPerimetro() { 
            perimetro = 2*(ancho + altura);
            Console.WriteLine($"El perimetro es = {perimetro}");
        }
    }
}
