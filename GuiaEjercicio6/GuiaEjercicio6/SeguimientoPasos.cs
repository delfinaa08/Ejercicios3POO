using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercicio6
{
    public class CalculadoraPasos
    {
        //Atributos y propiedades
        public string NombreUsuario;
        public double MetaDiaria;
        private int totalpasos;

        public string _NombreUsuario
        {
            get { return NombreUsuario; }
            set { NombreUsuario = value; }
        }
        public double _MetaDiaria
        {
            get { return MetaDiaria; }
            set { MetaDiaria = value; }
        }

        //Constructor
        public CalculadoraPasos(string NombreUsuario, double MetaDiaria) { 
            this.NombreUsuario= NombreUsuario;
            this.MetaDiaria = MetaDiaria;
            totalpasos = 0;
        }

        //Metodos
        public void RegistrarPasos(int pasos)
        {
            totalpasos = totalpasos + pasos;
        }

        public bool MetaCumplida()
        {
            return totalpasos >= MetaDiaria;
        }

        public void MostrarPasos()
        {
            Console.WriteLine($"Total de pasos: {totalpasos}");
        }
    }
}
