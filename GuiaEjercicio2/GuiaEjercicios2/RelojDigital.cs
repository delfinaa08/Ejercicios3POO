using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercicios2
{
    public class Reloj
    {
        //Atributos y Propiedades
        private int horas;
        private int minutos;
        private int segundos;

        //Encapsulamiento
        public int Hora { 
            get {  return horas; }
            set { horas = value; }
        }

        public int Minuto
        {
            get { return minutos; }
            set { minutos = value; }
        }

        public int Segundo
        {
            get { return segundos; }
            set { segundos = value; }
        }

        //Constructor
        public Reloj(int horas, int minutos, int segundos)
        {
            if(horas <0 || horas > 23)
            {
                Console.WriteLine("Las horas deben estar entre 0 y 23");
            }

            if(minutos <0 || minutos > 59)
            {
                Console.WriteLine("Los minutos deben estar entre 0 y 59");
            }

            if(segundos<0 || segundos > 59)
            {
                Console.WriteLine("Los segundos deben estar entre 0 y 59");
            }

            this.horas = horas;
            this.minutos = minutos;
            this.segundos = segundos;
        }

        //Metodo Mostrar hora
        public void MostrarHora()
        {
            Console.WriteLine($"{horas:D2}:{minutos:D2}:{segundos:D2}");
        }
    }
}
