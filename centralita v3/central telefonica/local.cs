using System.Text;

namespace ClassLibrary4
{
    public class Local : Llamada

    
    {
        public override bool Equals(object obj)
        {
            if (obj is Local)
            {
                return true;
            }

            return false;
        }

     
        public override float CostoLlamada
        {
            get
            {
                return costo;
            }
        }

       
        protected float costo = 1;



        public Local(string NroOrigen, float duracion, string NroDestino, float costo) : base(duracion, NroDestino, NroOrigen)  //trae de base

        {
            
            if (costo <= 0)
            {
                throw new ArgumentException("no sale nada");
            }

            this.costo = costo;
        }


        
        public Local(Llamada llamada, float costo) : this(llamada.NroOrigen, llamada.Duracion, llamada.NroDestino, costo)
        {

        }


        private float CalcularCosto()
        {
            return Duracion * costo;
        }





        
        protected override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(base.Mostrar());
            sb.AppendLine("Costo: " + CostoLlamada);

            return sb.ToString();
        }


        public override string ToString()  
        {
            return Mostrar();
        }

    }


}