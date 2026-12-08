using ClassLibrary4;
using System;
using System.Collections.Generic;
using System.Text;

namespace central_telefonica
{
    public class Centralita
    {
        private List<Llamada> listaDeLlamadas; 
        private string razonSocial; //significa nombre de la empresa

        public Centralita() //constructor sin parametros, inicializa la lista de llamadas como una nueva lista de llamadas sin nada adentro
        {
            this.listaDeLlamadas = new List<Llamada>();
        }

        public Centralita(string razonSocial) : this()  //llama a constructor sin parametros y incluye razon social
        {
            this.razonSocial = razonSocial;
        }

        public List<Llamada> Llamadas //propiedad de solo lectura, devuelve la lista de llamadas, esto lo hacemos para que no se pueda modificar desde afuera
        {
            get
            {
                return listaDeLlamadas;
            }
        }

        public enum TipoLlamada  
        {
            Local,
            Provincial,
            Todas
        }

        private float CalcularGanancia(TipoLlamada tipo)
        {
            float total = 0;

            foreach (Llamada llamada in listaDeLlamadas)
            {
                if (llamada is Local && tipo == TipoLlamada.Local)

                    total += ((Local)llamada).CostoLlamada;

                else if (llamada is Provincial && tipo == TipoLlamada.Provincial)
                {
                    total += ((Provincial)llamada).CostoLlamada;
                }
            }



            return total;
        }

        public float GananciaPorLocal
        {
            get
            {
                return CalcularGanancia(TipoLlamada.Local);
            }
        }

        public float GananciaPorProvincial
        {
            get
            {
                return CalcularGanancia(TipoLlamada.Provincial);
            }
        }

        public float GananciaPorTotal
        {
            get
            {
                return CalcularGanancia(TipoLlamada.Todas);
            }
        }

        public void OrdenarLlamadas()
        {
            listaDeLlamadas.Sort(Llamada.OrdenarPorDuracion);
        }

        private string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Razon social: " + razonSocial);
            sb.AppendLine("Ganancia total: " + GananciaPorTotal);
            sb.AppendLine("Ganancia local: " + GananciaPorLocal);
            sb.AppendLine("Ganancia provincial: " + GananciaPorProvincial);
            sb.AppendLine("Detalle de llamadas:");

            foreach (Llamada llamada in listaDeLlamadas) //con el agregar
            {
                sb.AppendLine(llamada.ToString());
            }

            return sb.ToString();
        }
        public static bool operator ==(Centralita centralita, Llamada llamada)
        {
            bool existe = false;

            foreach (Llamada llamadaLista in centralita.listaDeLlamadas)
            {
                if (llamadaLista == llamada) 
                {
                    existe = true;
                }
            }

            return existe;
        }

        public static bool operator !=(Centralita centralita, Llamada llamada)
        {
            return !(centralita == llamada);
        }

        private void AgregarLlamada(Llamada nuevaLlamada) 
        {
            listaDeLlamadas.Add(nuevaLlamada);
        }


        public static Centralita operator +(Centralita centralita, Llamada llamada)
        {
            if (centralita != llamada)
            {
                centralita.AgregarLlamada(llamada);
            }
            else
            {
                throw new CentralitaException("La llamada ya existe en la centralita. MENSAJE DE ERROR ", "Centralita", "operator +");
            }

            return centralita;
        }
    }





}
