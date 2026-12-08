namespace ui
{
    using central_telefonica;

    public partial class FrmMenu : Form
    {
        private Centralita centralita;
        public FrmMenu()
        {
            InitializeComponent();
            centralita = new Centralita("Mi Centralita");
        }

        //todos los click hacen lo mismo, crean un nuevo formulario FrmMostrar y le pasan la instancia de la clase Centralita
        //y el tipo de llamada  (Local, Provincial o Total).
        
        private void BtnFacturacionProvincial_Click(object sender, EventArgs e)
        {
            FrmMostrar mostrar = new FrmMostrar(centralita, "Provincial");
            mostrar.ShowDialog();
        }

        private void BtnFacturacionLocal_Click(object sender, EventArgs e)
        {
            FrmMostrar mostrar = new FrmMostrar(centralita, "Local");
            mostrar.ShowDialog();
        }

        private void BtnFacturacionTotal_Click_1(object sender, EventArgs e)
        {
            FrmMostrar mostrar = new FrmMostrar(centralita, "Total");
            mostrar.ShowDialog();
        }
        private void BtnSalir_Click(object sender, EventArgs e)
        { //cierra lol 
            Application.Exit();
        }
        private void BtnGenerarLlamada_Click_1(object sender, EventArgs e)
        {
            FrmLlamador llamador = new FrmLlamador(centralita);
            llamador.ShowDialog();
        }
        private void FrmMenu_Load(object? sender, EventArgs e)
        {
        }
    }
}