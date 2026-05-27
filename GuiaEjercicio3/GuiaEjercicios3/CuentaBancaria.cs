using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercicios3
{
   public class Cuenta
    {
        //Atributos y Propiedades
        private string titular;
        private double saldo;

        public string Titular
        {
            get { return titular; }
        }

        public double Saldo
        {
            get { return saldo; }
        }

        //Constructor
        public Cuenta(string titular,double saldo)
        {
            this.titular = titular;
            this.saldo = saldo;
        }

        //Metodos
        public void Depositar(double cantidad)
        {
            saldo = saldo + cantidad;
        }

        public void Retirar(double cantidad)
        {
            if (cantidad > saldo)
            {
                Console.WriteLine("El saldo es insuficiente");
            }
            else
            {
                saldo = saldo - cantidad;
                Console.WriteLine("Retiro exitoso");
            }
        }

    }
}
