
using System;
using central_telefonica;
using ClassLibrary4;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {

          

            Centralita centralita = new Centralita("sajgj");
            Local llamada = new Local("111", 30, "222", 5);

            static void RegistrarLlamada(Centralita centralita, Llamada llamada)
            {
                centralita = centralita + llamada; 
            }

            try
            {
                RegistrarLlamada(centralita, llamada); 
                RegistrarLlamada(centralita, llamada); 
            }
            catch (CentralitaException ex) 
            {
                Console.WriteLine("Mensaje: " + ex.Message);  
                Console.WriteLine("Clase: " + ex.NombreClase);
                Console.WriteLine("Metodo: " + ex.NombreMetodo);
            }
            finally
            {
                Console.WriteLine("Operacion finalizada.");
            }

          


            static void ProbarInnerException()
            {
                try
                {
                    int numero = int.Parse("hola"); 
                }
                catch (FormatException exog)
                {
                    throw new CentralitaException(
                        "Error al convertir el número.",
                        "Program",
                        "ProbarInnerException",
                        exog  //inner
                    );
                }


            }




            try
            {
                ProbarInnerException();  //llamamos al metodo que sabemos que se va a romper
            }
            catch (CentralitaException ex) 
            {
                Console.WriteLine("Mensaje: " + ex.Message);

                if (ex.InnerException != null)  //si la exog existe, mostrar por pantalla el tipo de excepcion que es
                {
                    Console.WriteLine("Excepcion original: " + ex.InnerException.GetType().Name);
                }
            }


            Console.WriteLine("funciono.");

            Console.ReadKey();
        }

        


        
       
    }
}


