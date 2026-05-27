using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercicio5
{
   class Producto
    {
        //Atributos y propiedades
        public int codigo;
        public string nombre;
        public double precio;

        public int Codigo
        {
            get {  return codigo; }
            set { codigo = value; }
        }
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public double Precio
        {
            get { return precio; }
        }

        //Constructor
        public Producto(int codigo, string nombre, double precio)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.precio = precio;
        }

        //Metodo
        public void AplicarDescuento(double porcentaje)
        {
            precio = precio - (precio * porcentaje / 100);
            Console.WriteLine("El descuento fue aplicado!\nLe queda un total de:");
        }
    }
}
