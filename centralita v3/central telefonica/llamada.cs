using ClassLibrary4;
using System.Text;

/// preguntar : ● Sobrescribir Equals(object obj): Local sólo será equivalente en tipo a otro Local; Provincial sólo a otro Provincial.


public abstract class Llamada
{

    
    protected float duracion;
    protected string nroDestino;
    protected string nroOrigen;

    
    public abstract float CostoLlamada
    {
        get;
    }

    public float Duracion
    {
        get

        { return duracion;}

       
    }

    public string NroDestino
    {
        get

        {return nroDestino;}
    }

    public string NroOrigen
    {
        get

        {return nroOrigen;}
    }


    
    public Llamada(float duracion, string nroDestino, string nroOrigen)
    {
        if (duracion <= 0)
        {
            throw new ArgumentException("llamada con duracion 0 ");
        }

        this.duracion = duracion;   
        this.nroDestino = nroDestino;
        this.nroOrigen = nroOrigen;
    }




 
    protected virtual string Mostrar()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("Duracion: " + Duracion);
        sb.AppendLine("Numero de destino: " + NroDestino);
        sb.AppendLine("Numero de origen: " + NroOrigen);

        return sb.ToString();
    }

   


    

    public static int OrdenarPorDuracion(Llamada llamada1, Llamada llamada2)  //nombres genericos que usaremos en test
    {
        if (llamada1.Duracion < llamada2.Duracion)
        {
            return -1; //si la primera llamada dura menos que la segunda te da -1.
        }
        else if (llamada1.Duracion > llamada2.Duracion)
        {
            return 1; //si la primera llamada dura MAS que la segunda te da 1
        }
        else
        {
            return 0; //si duran lo mismo da 0 
        }
    }

   
    public static bool operator ==(Llamada llamada1, Llamada llamada2)
    {
        bool iguales = false;

        if (llamada1 is null && llamada2 is null)   //dos vacios
        {
            iguales = true;
        }
        else if (!(llamada1 is null) && !(llamada2 is null))  
        {
            if (llamada1.Equals(llamada2) &&
                llamada1.NroOrigen == llamada2.NroOrigen &&    //compara datos
                llamada1.NroDestino == llamada2.NroDestino)
            {
                iguales = true;
            }
        }

        return iguales;
    }


    //lo contrario   
    public static bool operator !=(Llamada llamada1, Llamada llamada2)
    {
        return !(llamada1 == llamada2);
    }


}
