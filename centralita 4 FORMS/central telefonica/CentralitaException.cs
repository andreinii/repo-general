using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace central_telefonica
{
    public class CentralitaException : Exception 
    {
      
        private string nombreClase;
        private string nombreMetodo;


        public string NombreClase
        {
            get { return nombreClase; }
        }

        public string NombreMetodo
        {
            get { return nombreMetodo; }
        }

   
        public CentralitaException(string mensaje, string clase, string metodo) : base(mensaje) 
        {
            nombreClase = clase;
            nombreMetodo = metodo;
        }


        public CentralitaException(string mensaje, string clase, string metodo, Exception innerException) : base(mensaje, innerException)
        {
            nombreClase = clase;
            nombreMetodo = metodo;
        }

    }
}