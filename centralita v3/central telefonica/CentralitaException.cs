using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace central_telefonica
{
    public class CentralitaException : Exception 
    {
        //hereda de exception, es una excepcion personalizada que creamos nosotros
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

        //constructor que recibe mensaje, clase y metodo, y llama al constructor base de exception con el mensaje
        //de la base trae la propiedad message que es la que vamos a mostrar en el main, pero personalizado
        public CentralitaException(string mensaje, string clase, string metodo) : base(mensaje) 
        {
            nombreClase = clase;
            nombreMetodo = metodo;
        }


        //segundo constructor esta vez de 4 parametros, que usamos despues en el main de test para capturar una excepcion de bajo nivel y envolverla en centralitaexception
        public CentralitaException(string mensaje, string clase, string metodo, Exception innerException) : base(mensaje, innerException)
        {
            nombreClase = clase;
            nombreMetodo = metodo;
        }

    }
}