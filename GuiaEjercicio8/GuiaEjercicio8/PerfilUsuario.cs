using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjercicio8
{
   class Usuario
    {
        //Atributos y propiedades
        public string NombreUsuario;
        private string Contraseña;
        private string Email;
        
        //Encapsulamiento
        public string _Contraseña
        {
            get { return Contraseña; }
            set
            {
                if (value.Length >= 4)
                {
                    Contraseña = value;
                }
                else
                {
                    Console.WriteLine("La contraseña debe tener al menos 4 caracteres.");
                }
            }
        }

        //Constructor
        public Usuario(string NombreUsuario,string Contraseña, string Email)
        {
            this.NombreUsuario = NombreUsuario;
            this.Contraseña = Contraseña;
            this.Email = Email;
        }

        //Metodo
        public void CambiarContraseña(string antigua, string nueva)
        {
            if(Contraseña == antigua)
            {
                Contraseña = nueva;
                Console.WriteLine("Contraseña actualizada correctamente.");
            }else {
                Console.WriteLine("La contraseña antigua es incorrecta.");
            }

        }
}
}
