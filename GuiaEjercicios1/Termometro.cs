using System;
using System.Collections.Generic;
using System.Text;

namespace GuiaEjercicios1
{
    public class Termometro
    {
        //Atributos y Propiedades
        public double Celsius;

        //Encapsulamiento y Validación (En el set)
        public double TempCelsius
        {
            get {return Celsius;}
            set { if (value < -273.15)
                {
                    Console.WriteLine("No se permiten temperaturas menores al 0 absoluto.");
                }
                else
                {
                    Celsius = value;
                }
            }
        }

        //Constructor
        public Termometro(double Celsius)
        {
            this.Celsius = Celsius;
        }

        //Metodos: Fahrenheit y Kelvin
        public double Fahrenheit() //Ponemos public double y no void porque: void -> no devuelve nada. double --> devuelve un double
        {
            return (Celsius * 9 / 5) + 32;
        }

        public double Kelvin()
        {
            return (Celsius + 273.15);
        }
    }
}
