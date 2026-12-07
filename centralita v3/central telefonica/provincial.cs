using System.Text;

namespace ClassLibrary4
{


    public class Provincial : Llamada
    {

   
        public override bool Equals(object obj)
        {
            if (obj is Provincial)
            {
                return true;
            }

            return false;
        }

       
        public override float CostoLlamada
        {
            get
            {
                return CalcularCosto();
            }
        }
        protected Franja franjaHoraria;
        public enum Franja  //lista 
        {
            Franja_1,
            Franja_2,
            Franja_3
        }


        
        public Provincial(string origen, Franja franja, float duracion, string destino)
            : base(duracion, destino, origen)
        {
            this.franjaHoraria = franja;
        }


         public Provincial(Franja franja, Llamada llamada)
            : this(llamada.NroOrigen, franja, llamada.Duracion, llamada.NroDestino)
        {

       }



       
        private float CalcularCosto()
        {
            float costoUnidad = 0;

            switch (franjaHoraria)
            {
                case Franja.Franja_1:
                    costoUnidad = 0.99f;
                    break;

                case Franja.Franja_2:
                    costoUnidad = 1.25f;
                    break;

                case Franja.Franja_3:
                    costoUnidad = 0.66f;
                    break;
            }

            return Duracion * costoUnidad;
        }

        public override string ToString()  
        {
            return Mostrar();
        }
        protected override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            sb.AppendLine("Franja horaria: " + franjaHoraria);
            sb.AppendLine("Costo: " + CostoLlamada);

            return sb.ToString();
        }
    }


}