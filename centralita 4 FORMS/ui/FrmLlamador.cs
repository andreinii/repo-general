using central_telefonica;
using ClassLibrary4;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ui
{  //El formulario deberá abrirse centrado con respecto a FrmMenu. perdon no encontre como hacer eso
    public partial class FrmLlamador : Form
    {
        private Centralita centralita;

        private Random random = new Random();
        public Centralita Centralita
        {
            get { return centralita; }  ///exponerla mediante una propiedad publica de solo lectura 
        }
        public FrmLlamador(Centralita centralita) //esto es un constructor que recibe una instancia de la clase Centralita como parámetro.
        {
            InitializeComponent();
            this.centralita = centralita;
        }
        private void FrmLlamador_Load(object? sender, EventArgs e)
        {
            //cmbFranja se cargará con todos los valores del enumerado Franja. La selección deberá convertirse
            //nuevamente al tipo Franja al crear una llamada Provincial.


            cmbFranja.Items.Add(Provincial.Franja.Franja_1);
            cmbFranja.Items.Add(Provincial.Franja.Franja_2);
            cmbFranja.Items.Add(Provincial.Franja.Franja_3);

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }





        private void btnNUMERAL_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "#";
        }

        private void txtNroDestino_TextChanged(object sender, EventArgs e)
        {
            if (txtNroDestino.Text.StartsWith("#"))
            {
                cmbFranja.Enabled = true;
            }
            else
            {
                cmbFranja.Enabled = false;
            }
        }

        private void btn0_Click_1(object sender, EventArgs e)
        {
            txtNroDestino.Text += "0";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "1";


        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtNroDestino.Text += "9";


        }

        private void btnNUMERAL_Click_1(object sender, EventArgs e)
        {
            txtNroDestino.Text += "#";
        }

        private void btnLlamar_Click(object sender, EventArgs e)
        {

            //validamos que los campos de origen y destino no estén vacíos antes de crear la llamada.
            //Si alguno de ellos está vacío, se muestra un mensaje de error


            if (string.IsNullOrWhiteSpace(txtNroOrigen.Text) ||
                string.IsNullOrWhiteSpace(txtNroDestino.Text))
            {
                MessageBox.Show("Debe ingresar origen y destino.");
                return;
            }

            float duracion = random.Next(1, 51);


            //INTENTAMOS CREAR UNA LLAMADA, TRAEMOS LA INSTANCIA DE LA CLASE CENTRALITA,
            // le sumamos la llamada que creamos  
            try
            {
                Llamada llamada;

                if (txtNroDestino.Text.StartsWith("#"))
                {
                    if (cmbFranja.SelectedItem == null)
                    {
                        MessageBox.Show("Debe seleccionar una franja horaria.");
                        return;
                    }

                    Provincial.Franja franja =
                        (Provincial.Franja)cmbFranja.SelectedItem;

                    llamada = new Provincial(
                        txtNroOrigen.Text,
                        franja,
                        duracion,
                        txtNroDestino.Text
                    );
                }
                else
                { //si no empieza con #, es una llamada local, el random esta definido arriba 
                    float costo = (float)(random.NextDouble() * (5.6 - 0.5) + 0.5);

                    llamada = new Local(
                        txtNroOrigen.Text,
                        duracion,
                        txtNroDestino.Text,
                        costo
                    );
                }

                centralita = centralita + llamada; //esto internamente funciona como centralita.AgregarLlamada(llamada)
            }
            catch (CentralitaException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNroOrigen.Clear();
            txtNroDestino.Clear();
            cmbFranja.SelectedIndex = -1;
            cmbFranja.Enabled = false;
        }
    }
}