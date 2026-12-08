using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using central_telefonica;
using ClassLibrary4; 

namespace ui
{
    public partial class FrmMostrar : Form
    {
        private Centralita centralita;
        private Centralita.TipoLlamada tipo;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]  ///le voy a ser sincero no tengo la menor idea porque me pide esto pero no funciona si no lo uso.

        [Browsable(false)] //tiene algo que ver con Tipo y el hecho de que solo sea setter, por una particularidad de forms, como que no puede llamarlo desde el designer?
        public Centralita.TipoLlamada Tipo
        {
            set { tipo = value; }
        }

        public FrmMostrar(Centralita centralita, string tipo)
        {
            InitializeComponent();

            this.centralita = centralita;

            if (tipo == "Total")
            {
                this.tipo = Centralita.TipoLlamada.Todas; ///porque el enunciado las llamaba "Total" y en la clase centralita se llama "Todas"
            }
            else
            {
                this.tipo = (Centralita.TipoLlamada)Enum.Parse(
                    typeof(Centralita.TipoLlamada), tipo);
            }

           
            ConfigurarYMostrar(); // Ejecuta la configuración del RichTextBox y carga el texto según el criterio elegido
        }

        private void FrmMostrar_Load(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        
        private void ConfigurarYMostrar()
        {
            richTextBox1.ReadOnly = true;
            richTextBox1.Dock = DockStyle.Fill;

            // Si por algún motivo no se pasó una centralita válida, corta acá para no tirar NullReferenceException
            if (centralita == null)
            {
                return;
            }
            // Acumula las líneas de texto que vamos a mostrar en pantalla
            string contenido = "";

            // Guarda el monto de ganancia/facturación que corresponda al criterio seleccionado
            float facturacion = 0;
            


            foreach (Llamada llamada in centralita.Llamadas)
            {
                

                //CORRESPONDE MOSTRAR es true si el tipo es Todas, o si el tipo es Local y la llamada es Local, o si el tipo es Provincial Y asi..
                bool correspondeMostrar = tipo == Centralita.TipoLlamada.Todas  
                    || (tipo == Centralita.TipoLlamada.Local && llamada is Local)
                    || (tipo == Centralita.TipoLlamada.Provincial && llamada is Provincial);

                if (correspondeMostrar) 
                {
                    // Usa ToString() el que estaba sobrescripto y agrega un salto de línea
                    contenido += llamada.ToString() + Environment.NewLine;
                }
            }

            // segun q sea , agarra los datos correspondientes desde Centralita para mostrar la facturacion 
            if (tipo == Centralita.TipoLlamada.Todas)
            {
                facturacion = centralita.GananciaPorTotal;
                contenido = "COMPLETO = " + Environment.NewLine + contenido;
            }
            else if (tipo == Centralita.TipoLlamada.Local)
            {
                facturacion = centralita.GananciaPorLocal;
                contenido = " LOCALES =" + Environment.NewLine + contenido;
            }
            else if (tipo == Centralita.TipoLlamada.Provincial)
            {
                facturacion = centralita.GananciaPorProvincial;
                contenido = " PROVINCIALES =" + Environment.NewLine + contenido;
            }

            // Escribe todo el resultado de una sola vez dentro del RichTextBox
            richTextBox1.Text = contenido + Environment.NewLine + "Facturación: " + facturacion;
        }
    }
}