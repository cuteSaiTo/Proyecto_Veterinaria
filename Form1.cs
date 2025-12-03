namespace Proyecto_Veterinaria
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrarMascota_Click(object sender, EventArgs e)
        {
            FrmRegistrarMascota frm = new FrmRegistrarMascota();
            frm.Show();

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegistrarVacuna_Click(object sender, EventArgs e)
        {
            FrmRegistrarVacuna frm = new FrmRegistrarVacuna();
            frm.Show();
        }

        private void btnConsultarMascota_Click(object sender, EventArgs e)
        {
            FrmConsultarMascota frm = new FrmConsultarMascota();
            frm.Show();
        }

        private void btnCitasProximas_Click(object sender, EventArgs e)
        {
            FrmCitasProximas frm = new FrmCitasProximas();
            frm.Show();
        }
    }
}
